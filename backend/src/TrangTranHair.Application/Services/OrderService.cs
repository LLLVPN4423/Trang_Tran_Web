using TrangTranHair.Application.Common;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Services;

public sealed partial class OrderService(
    IProductRepository productRepository,
    IServiceRepository serviceRepository,
    IOrderRepository orderRepository,
    IPromotionService promotionService,
    ILoyaltyService loyaltyService,
    ICustomerRepository customerRepository,
    IAppointmentRepository appointmentRepository,
    ICommerceSettingsService commerceSettings) : IOrderService
{
    public const int StockReservationMinutes = 15;
    public const int CodStockReservationMinutes = 48 * 60;

    public static int GetReservationMinutes(Order order) =>
        order.Kind == OrderKind.ServiceInvoice ? (int)ServiceInvoicePendingExpiry.TotalMinutes
        : order.PaymentMethod == PaymentMethod.COD ? CodStockReservationMinutes
        : StockReservationMinutes;

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (!await commerceSettings.IsRetailOrderingOnlineAsync(cancellationToken))
            throw new ValidationException("retail", "Đặt mua sản phẩm trực tuyến đang tắt. Liên hệ salon hoặc mua tại tiệm.");

        await ReleaseExpiredPendingReservationsAsync(cancellationToken);

        ValidateRequest(request);

        var orderItems = new List<OrderItem>();
        decimal subtotal = 0;

        foreach (var item in request.Items)
        {
            if (item.ItemType != OrderItemType.Product)
                throw new ValidationException("items", "Online checkout chỉ hỗ trợ sản phẩm. Dịch vụ vui lòng đặt lịch trên trang chủ.");

            var orderItem = await BuildProductItemAsync(item, cancellationToken);
            orderItems.Add(orderItem);
            subtotal += orderItem.Subtotal;
        }

        decimal discount = 0;
        string? promotionCode = null;

        if (!string.IsNullOrWhiteSpace(request.PromoCode))
        {
            var promo = await promotionService.ValidateAsync(request.PromoCode, subtotal, cancellationToken);
            if (!promo.IsValid)
                throw new ValidationException("promoCode", promo.Message ?? "Invalid promotion.");

            discount = promo.DiscountAmount;
            promotionCode = request.PromoCode.Trim().ToUpperInvariant();
        }

        var subtotalAfterPromo = Math.Max(0, subtotal - discount);
        var pointsRedeemed = 0;
        var pointsDiscount = 0m;

        if (!string.IsNullOrWhiteSpace(request.CustomerId) && request.PointsToRedeem > 0)
        {
            var customer = await customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
                ?? throw new NotFoundException("Customer not found.");

            var maxPoints = loyaltyService.CalculateMaxRedeemablePoints(customer.LoyaltyPoints, subtotalAfterPromo);
            pointsRedeemed = Math.Min(request.PointsToRedeem, maxPoints);
            pointsDiscount = loyaltyService.CalculateRedeemDiscount(pointsRedeemed);

            if (pointsRedeemed > 0 && pointsRedeemed % LoyaltyService.RedeemRatePoints != 0)
                throw new ValidationException("pointsToRedeem", "Invalid points amount.");
        }

        var total = Math.Max(0, subtotalAfterPromo - pointsDiscount);
        var shippingFee = 0m;
        ShippingZone? shippingZone = null;
        var fulfillmentStatus = FulfillmentStatus.None;

        if (request.FulfillmentMethod == FulfillmentMethod.Delivery)
        {
            if (request.ShippingZone is null)
                throw new ValidationException("shippingZone", "Vui lòng chọn khu vực giao hàng.");

            shippingZone = request.ShippingZone.Value;
            shippingFee = ShippingCalculator.GetFee(shippingZone.Value);
            total += shippingFee;

            fulfillmentStatus = request.PaymentMethod == PaymentMethod.COD
                ? FulfillmentStatus.AwaitingApproval
                : FulfillmentStatus.None;
        }

        var pointsEarned = loyaltyService.CalculateEarnPoints(total);

        var order = new Order
        {
            Kind = OrderKind.Retail,
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerEmail = request.CustomerEmail?.Trim(),
            Notes = request.Notes?.Trim(),
            Items = orderItems,
            SubtotalAmount = subtotal,
            DiscountAmount = discount + pointsDiscount,
            PromotionCode = promotionCode,
            PointsRedeemed = pointsRedeemed,
            PointsEarned = pointsEarned,
            TotalAmount = total,
            Status = OrderStatus.Pending,
            PaymentMethod = request.PaymentMethod,
            FulfillmentMethod = request.FulfillmentMethod,
            DeliveryAddress = request.FulfillmentMethod == FulfillmentMethod.Delivery
                ? request.DeliveryAddress?.Trim()
                : null,
            ShippingFee = shippingFee,
            ShippingZone = shippingZone,
            FulfillmentStatus = fulfillmentStatus,
            PaymentCode = $"DH{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            AccessToken = AccessTokenGenerator.Create(),
        };

        return MapToResponse(await PlaceOrderAsync(order, reserveStock: true, cancellationToken));
    }

    /// <summary>Counts the promo code, takes points and stock, then saves. Everything taken is returned if a later step fails.</summary>
    private Task<Order> PlaceOrderAsync(Order order, bool reserveStock, CancellationToken cancellationToken) =>
        WithUndoAsync(async undo =>
        {
            order.Id = Guid.NewGuid().ToString();

            if (order.PromotionCode is { } code)
            {
                await promotionService.ApplyUsageAsync(code, cancellationToken: cancellationToken);
                undo.Push(() => promotionService.ReleaseUsageAsync(code));
            }

            await RedeemOrderPointsAsync(order, undo, cancellationToken);

            if (reserveStock)
            {
                await ReserveStockForOrderAsync(order, cancellationToken);
                undo.Push(() => ReleaseStockForOrderAsync(order, CancellationToken.None));
                order.StockReserved = true;
                order.StockReservedAt = DateTime.UtcNow;
            }

            return await orderRepository.CreateAsync(order, cancellationToken);
        });

    private async Task RedeemOrderPointsAsync(Order order, Stack<Func<Task>> undo, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerId) || order.PointsRedeemed <= 0) return;

        var (customerId, points, orderId) = (order.CustomerId, order.PointsRedeemed, order.Id);
        await loyaltyService.RedeemPointsAsync(customerId, points, orderId, cancellationToken);
        undo.Push(() => loyaltyService.RefundRedeemedPointsAsync(customerId, points, orderId));
    }

    private static async Task<T> WithUndoAsync<T>(Func<Stack<Func<Task>>, Task<T>> work)
    {
        var undo = new Stack<Func<Task>>();
        try
        {
            return await work(undo);
        }
        catch
        {
            while (undo.TryPop(out var step)) await step();
            throw;
        }
    }

    public async Task<OrderResponse> GetOrderAsync(string id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        return MapToResponse(order);
    }

    public async Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(
        OrderStatus? status = null,
        string? phone = null,
        string? customerId = null,
        OrderKind? kind = null,
        CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(status, phone, customerId, kind, appointmentId: null, cancellationToken);
        return orders
            .OrderByDescending(o => o.CreatedAt)
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<OrderResponse> UpdateStatusAsync(string id, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        if (order.Status == status)
            return MapToResponse(order);

        if (status == OrderStatus.Paid)
            return await ConfirmPaymentAsync(id, null, cancellationToken);

        // Reopening a closed order would take stock twice and leave points out of step.
        var cancelled = status == OrderStatus.Cancelled ? await TryCancelPendingAsync(id, cancellationToken) : null;
        return cancelled is not null
            ? MapToResponse(cancelled)
            : throw new ValidationException("status", "Đơn đã thanh toán hoặc đã hủy, không đổi trạng thái được nữa.");
    }

    /// <summary>
    /// Cancels a pending order and returns its stock, points and promo use. The status changes first and atomically,
    /// so two requests cancelling the same order cannot both return them.
    /// </summary>
    private async Task<Order?> TryCancelPendingAsync(string id, CancellationToken cancellationToken)
    {
        var heldStock = false;
        var order = await orderRepository.TryUpdateAsync(id, o =>
        {
            if (o.Status != OrderStatus.Pending) return false;

            heldStock = o.StockReserved;
            o.StockReserved = false;
            o.StockReservedAt = null;
            o.Status = OrderStatus.Cancelled;
            return true;
        }, cancellationToken);
        if (order is null) return null;

        // The order is closed now: finish even if the caller disconnects.
        if (heldStock)
            await ReleaseStockForOrderAsync(order, CancellationToken.None);
        if (!string.IsNullOrWhiteSpace(order.CustomerId) && order.PointsRedeemed > 0)
            await loyaltyService.RefundRedeemedPointsAsync(order.CustomerId, order.PointsRedeemed, order.Id, CancellationToken.None);
        if (!string.IsNullOrWhiteSpace(order.PromotionCode))
            await promotionService.ReleaseUsageAsync(order.PromotionCode, CancellationToken.None);

        return order;
    }

    public async Task<OrderResponse> ConfirmPaymentAsync(
        string id,
        string? sePayTransactionId = null,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        if (order.Status == OrderStatus.Paid)
            return MapToResponse(order);

        // Transfers are checked by hand, often after the hold expired and the order was cancelled automatically.
        // The money has arrived, so staff can still confirm it as long as stock and points are available.
        var expected = order.Status;
        var reopening = expected == OrderStatus.Cancelled;
        if (reopening && order.PaymentMethod != PaymentMethod.BankTransfer)
            throw new ValidationException("status", "Đơn đã hủy, không xác nhận thanh toán được nữa.");

        var paid = await WithUndoAsync(async undo =>
        {
            if (reopening)
                await RedeemOrderPointsAsync(order, undo, cancellationToken);

            if (!order.StockReserved)
            {
                await DeductStockForOrderAsync(order, cancellationToken);
                undo.Push(() => ReleaseStockForOrderAsync(order, CancellationToken.None));
            }

            var updated = await orderRepository.TryUpdateAsync(id, o =>
            {
                if (o.Status != expected) return false;

                o.Status = OrderStatus.Paid;
                o.PaidAt = DateTime.UtcNow;
                o.StockReserved = false;
                o.StockReservedAt = null;

                if (!string.IsNullOrWhiteSpace(sePayTransactionId))
                    o.SePayTransactionId = sePayTransactionId;

                if (o.FulfillmentMethod == FulfillmentMethod.Delivery && o.FulfillmentStatus == FulfillmentStatus.None)
                {
                    o.FulfillmentStatus = FulfillmentStatus.Approved;
                    o.ApprovedAt = DateTime.UtcNow;
                }
                return true;
            }, cancellationToken);

            if (updated is null)
                while (undo.TryPop(out var step)) await step();
            return updated;
        });

        if (paid is null)
        {
            // Someone else changed the order in the meantime.
            var latest = await orderRepository.GetByIdAsync(id, cancellationToken);
            return latest?.Status == OrderStatus.Paid
                ? MapToResponse(latest)
                : throw new ValidationException("status", "Đơn vừa được thay đổi, vui lòng tải lại.");
        }

        if (reopening && !string.IsNullOrWhiteSpace(paid.PromotionCode))
            await promotionService.ApplyUsageAsync(paid.PromotionCode, enforceLimit: false, cancellationToken);

        if (!string.IsNullOrWhiteSpace(paid.CustomerId))
            await loyaltyService.EarnPointsForOrderAsync(paid.CustomerId, paid.Id, paid.TotalAmount, cancellationToken);

        await CompleteLinkedAppointmentIfNeededAsync(paid, cancellationToken);

        return MapToResponse(paid);
    }

    public async Task<OrderResponse> ApproveFulfillmentAsync(string id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        if (order.FulfillmentMethod != FulfillmentMethod.Delivery)
            throw new ValidationException("fulfillmentMethod", "Chỉ đơn giao hàng mới cần duyệt.");

        if (order.PaymentMethod != PaymentMethod.COD)
            throw new ValidationException("paymentMethod", "Chỉ đơn COD cần duyệt trước khi giao.");

        if (order.FulfillmentStatus != FulfillmentStatus.AwaitingApproval)
            throw new ValidationException("fulfillmentStatus", "Đơn không ở trạng thái chờ duyệt.");

        if (order.Status == OrderStatus.Cancelled)
            throw new ValidationException("status", "Không thể duyệt đơn đã hủy.");

        order.FulfillmentStatus = FulfillmentStatus.Approved;
        order.ApprovedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await orderRepository.UpdateAsync(order, cancellationToken);
        return MapToResponse(updated);
    }

    public async Task<OrderResponse> UpdateShipmentAsync(
        string id,
        UpdateShipmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        if (order.FulfillmentMethod != FulfillmentMethod.Delivery)
            throw new ValidationException("fulfillmentMethod", "Chỉ đơn giao hàng mới có vận chuyển.");

        if (order.FulfillmentStatus != FulfillmentStatus.Approved)
            throw new ValidationException("fulfillmentStatus", "Đơn cần được duyệt trước khi giao hàng.");

        if (string.IsNullOrWhiteSpace(request.TrackingCode))
            throw new ValidationException("trackingCode", "Mã vận đơn là bắt buộc.");

        order.TrackingCode = request.TrackingCode.Trim();
        order.TrackingUrl = string.IsNullOrWhiteSpace(request.TrackingUrl) ? null : request.TrackingUrl.Trim();
        order.Carrier = string.IsNullOrWhiteSpace(request.Carrier) ? null : request.Carrier.Trim();
        order.FulfillmentStatus = FulfillmentStatus.Shipped;
        order.ShippedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await orderRepository.UpdateAsync(order, cancellationToken);
        return MapToResponse(updated);
    }

    public async Task<OrderResponse> MarkDeliveredAsync(string id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        if (order.FulfillmentMethod != FulfillmentMethod.Delivery)
            throw new ValidationException("fulfillmentMethod", "Chỉ đơn giao hàng mới có trạng thái đã giao.");

        if (order.FulfillmentStatus != FulfillmentStatus.Shipped)
            throw new ValidationException("fulfillmentStatus", "Đơn cần ở trạng thái đang giao.");

        order.FulfillmentStatus = FulfillmentStatus.Delivered;
        order.DeliveredAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await orderRepository.UpdateAsync(order, cancellationToken);
        return MapToResponse(updated);
    }

    public async Task<OrderResponse> ConfirmReceivedAsync(
        string id,
        string? accessToken,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        EnsureCustomerAccess(order, accessToken);

        if (order.FulfillmentStatus == FulfillmentStatus.Completed)
            return MapToResponse(order);

        if (order.FulfillmentMethod == FulfillmentMethod.Delivery)
        {
            if (order.FulfillmentStatus != FulfillmentStatus.Delivered)
                throw new ValidationException("fulfillmentStatus", "Chỉ xác nhận khi đơn đã giao tới bạn.");
        }
        else if (order.Status != OrderStatus.Paid)
        {
            throw new ValidationException("status", "Đơn nhận tại salon cần thanh toán trước khi xác nhận.");
        }

        order.FulfillmentStatus = FulfillmentStatus.Completed;
        order.CompletedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await orderRepository.UpdateAsync(order, cancellationToken);
        return MapToResponse(updated);
    }

    public async Task<OrderResponse> SubmitDisputeAsync(
        string id,
        SubmitDisputeRequest request,
        string? accessToken,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Order '{id}' not found.");

        EnsureCustomerAccess(order, accessToken);

        if (order.FulfillmentMethod != FulfillmentMethod.Delivery)
            throw new ValidationException("fulfillmentMethod", "Khiếu nại chỉ áp dụng cho đơn giao hàng.");

        if (order.FulfillmentStatus is not (FulfillmentStatus.Shipped or FulfillmentStatus.Delivered))
            throw new ValidationException("fulfillmentStatus", "Chỉ khiếu nại khi đơn đang giao hoặc đã giao.");

        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new ValidationException("reason", "Vui lòng chọn lý do khiếu nại.");

        order.DisputeReason = request.Reason.Trim();
        order.DisputeNotes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        order.DisputedAt = DateTime.UtcNow;
        order.FulfillmentStatus = FulfillmentStatus.Disputed;
        order.UpdatedAt = DateTime.UtcNow;

        var updated = await orderRepository.UpdateAsync(order, cancellationToken);
        return MapToResponse(updated);
    }

    public async Task<IReadOnlyList<OrderResponse>> ListGuestOrdersAsync(string phone, CancellationToken cancellationToken = default)
    {
        var normalized = PhoneNormalizer.Normalize(phone);
        if (string.IsNullOrEmpty(normalized)) return [];

        var orders = await orderRepository.GetAllAsync(cancellationToken: cancellationToken);
        return orders
            .Where(o => string.IsNullOrWhiteSpace(o.CustomerId)
                && o.Status != OrderStatus.Cancelled
                && PhoneNormalizer.Normalize(o.CustomerPhone) == normalized)
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<int> LinkGuestOrdersAsync(string customerId, IEnumerable<string> orderIds, CancellationToken cancellationToken = default)
    {
        var linked = 0;
        foreach (var orderId in orderIds)
        {
            var order = await orderRepository.TryUpdateAsync(orderId, o =>
            {
                if (!string.IsNullOrWhiteSpace(o.CustomerId)) return false;
                o.CustomerId = customerId;
                return true;
            }, cancellationToken);
            if (order is not null) linked++;
        }

        return linked;
    }

    private Task ReserveStockForOrderAsync(Order order, CancellationToken cancellationToken) =>
        TakeStockAsync(order, skipMissingProducts: false, cancellationToken);

    private async Task TakeStockAsync(Order order, bool skipMissingProducts, CancellationToken cancellationToken)
    {
        var taken = new List<OrderItem>();
        foreach (var item in order.Items.Where(i => i.ItemType == OrderItemType.Product))
        {
            if (await productRepository.TryAdjustStockAsync(item.ItemId, -item.Quantity, cancellationToken))
            {
                taken.Add(item);
                continue;
            }

            var product = await productRepository.GetByIdAsync(item.ItemId, cancellationToken);
            if (product is null && skipMissingProducts) continue;

            foreach (var done in taken)
                await productRepository.TryAdjustStockAsync(done.ItemId, done.Quantity, cancellationToken);

            if (product is null)
                throw new NotFoundException($"Product '{item.ItemId}' not found.");
            throw new ValidationException("stock", $"Không đủ tồn kho cho '{product.Name}'.");
        }
    }

    private async Task ReleaseStockForOrderAsync(Order order, CancellationToken cancellationToken)
    {
        foreach (var item in order.Items.Where(i => i.ItemType == OrderItemType.Product))
        {
            await productRepository.TryAdjustStockAsync(item.ItemId, item.Quantity, cancellationToken);
        }
    }

    private async Task ReleaseExpiredPendingReservationsAsync(CancellationToken cancellationToken)
    {
        var pending = await orderRepository.GetAllAsync(OrderStatus.Pending, cancellationToken: cancellationToken);
        var now = DateTime.UtcNow;

        foreach (var order in pending.Where(o => o.StockReserved))
        {
            var reservedAt = order.StockReservedAt ?? order.CreatedAt;
            var expiresAt = reservedAt.AddMinutes(GetReservationMinutes(order));
            if (expiresAt >= now)
                continue;

            await TryCancelPendingAsync(order.Id, cancellationToken);
        }

        foreach (var order in pending.Where(o =>
                     o.Kind == OrderKind.ServiceInvoice &&
                     !o.StockReserved &&
                     o.PaymentMethod == PaymentMethod.BankTransfer))
        {
            if (order.CreatedAt.Add(OrderService.ServiceInvoicePendingExpiry) >= now)
                continue;

            await TryCancelPendingAsync(order.Id, cancellationToken);
        }
    }

    private Task DeductStockForOrderAsync(Order order, CancellationToken cancellationToken) =>
        TakeStockAsync(order, skipMissingProducts: true, cancellationToken);

    private static void ValidateRequest(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName))
            throw new ValidationException("customerName", "Customer name is required.");

        if (string.IsNullOrWhiteSpace(request.CustomerPhone))
            throw new ValidationException("customerPhone", "Customer phone is required.");

        if (request.Items is null || request.Items.Count == 0)
            throw new ValidationException("items", "At least one item is required.");

        if (request.Items.Any(i => i.ItemType != OrderItemType.Product))
            throw new ValidationException("items", "Online checkout chỉ hỗ trợ sản phẩm. Dịch vụ vui lòng đặt lịch trên trang chủ.");

        if (request.FulfillmentMethod == FulfillmentMethod.Delivery
            && string.IsNullOrWhiteSpace(request.DeliveryAddress))
            throw new ValidationException("deliveryAddress", "Vui lòng nhập địa chỉ giao hàng.");
    }

    private async Task<OrderItem> BuildProductItemAsync(CreateOrderItemRequest item, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(item.ItemId, cancellationToken)
            ?? throw new NotFoundException($"Product '{item.ItemId}' not found.");

        if (!product.IsActive)
            throw new ValidationException("itemId", $"Product '{product.Name}' is not available.");

        if (item.Quantity < 1)
            throw new ValidationException("quantity", "Quantity must be at least 1.");

        if (product.Stock < item.Quantity)
            throw new ValidationException("quantity", $"Insufficient stock for '{product.Name}'.");

        return new OrderItem
        {
            ItemId = product.Id,
            ItemType = OrderItemType.Product,
            Name = product.Name,
            Quantity = item.Quantity,
            UnitPrice = product.Price,
        };
    }

    private static void EnsureCustomerAccess(Order order, string? accessToken)
    {
        if (AccessTokenGenerator.Matches(order.AccessToken, accessToken))
            return;

        throw new ValidationException("accessToken", "Không có quyền thực hiện thao tác này.");
    }

    private static OrderResponse MapToResponse(Order order) =>
        new(
            order.Id,
            order.Kind,
            order.AppointmentId,
            order.InternalNotes,
            order.ManualDiscountAmount,
            order.CreatedByAdminUid,
            order.CustomerId,
            order.CustomerName,
            order.CustomerPhone,
            order.CustomerEmail,
            order.Notes,
            order.Items.Select(i => new OrderItemResponse(
                i.ItemId, i.ItemType, i.Name, i.Quantity, i.UnitPrice, i.HairSize, i.Subtotal)).ToList(),
            order.SubtotalAmount,
            order.DiscountAmount,
            order.PromotionCode,
            order.PointsRedeemed,
            order.PointsEarned,
            order.TotalAmount,
            order.Status,
            order.PaymentMethod,
            order.FulfillmentMethod,
            order.DeliveryAddress,
            order.ShippingFee,
            order.ShippingZone,
            order.FulfillmentStatus,
            order.TrackingCode,
            order.TrackingUrl,
            order.Carrier,
            order.ApprovedAt,
            order.ShippedAt,
            order.DeliveredAt,
            order.CompletedAt,
            order.DisputeReason,
            order.DisputeNotes,
            order.DisputedAt,
            order.PaymentCode,
            order.AccessToken,
            order.CreatedAt,
            order.PaidAt);
}

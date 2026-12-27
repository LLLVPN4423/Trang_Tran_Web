using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TrangTranHair.Application.Common;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Exceptions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(
    IOrderService orderService,
    ICurrentUserService currentUser,
    IAdminAccessService adminAccess,
    ICommerceSettingsService commerceSettings) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting("public-writes")]
    public async Task<ActionResult<OrderResponse>> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var enriched = request with
        {
            // Never trust a customer id from the body: guests could spend someone else's points.
            CustomerId = currentUser.IsAuthenticated ? currentUser.UserId : null,
        };

        var order = await orderService.CreateOrderAsync(enriched, ct);
        return CreatedAtAction(nameof(GetById), new { id = order.Id, token = order.AccessToken }, order);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponse>> GetById(string id, [FromQuery] string? token, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, ct);

        if (await adminAccess.IsAdminAsync(User, ct))
        {
            await EnsureSalonRetailOrderAccessAsync(order, ct);
            return Ok(order);
        }

        if (currentUser.IsAuthenticated
            && !string.IsNullOrWhiteSpace(currentUser.UserId)
            && order.CustomerId == currentUser.UserId)
            return Ok(order);

        if (AccessTokenGenerator.Matches(order.AccessToken, token))
            return Ok(order);

        return Unauthorized(new { message = "Không có quyền xem đơn hàng này." });
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> List(
        [FromQuery] OrderStatus? status,
        [FromQuery] string? phone,
        [FromQuery] OrderKind? kind,
        CancellationToken ct)
    {
        if (await adminAccess.IsAdminAsync(User, ct))
        {
            await EnsureSalonRetailListQueryAsync(kind, ct);

            var list = await orderService.ListOrdersAsync(status, phone, null, kind, ct);
            if (!await SalonMayAccessRetailOpsAsync(ct))
                list = list.Where(o => o.Kind != OrderKind.Retail).ToList();

            return Ok(list);
        }

        if (string.IsNullOrWhiteSpace(currentUser.UserId))
            return Unauthorized();

        return Ok(await orderService.ListOrdersAsync(status, phone, currentUser.UserId, kind: null, ct));
    }

    [HttpPatch("{id}/status")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(
        string id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken ct)
    {
        await EnsureSalonRetailOrderAccessByIdAsync(id, ct);
        return Ok(await orderService.UpdateStatusAsync(id, request.Status, ct));
    }

    [HttpPost("{id}/approve")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<OrderResponse>> ApproveFulfillment(string id, CancellationToken ct)
    {
        await EnsureSalonRetailOrderAccessByIdAsync(id, ct);
        return Ok(await orderService.ApproveFulfillmentAsync(id, ct));
    }

    [HttpPatch("{id}/shipment")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<OrderResponse>> UpdateShipment(
        string id,
        [FromBody] UpdateShipmentRequest request,
        CancellationToken ct)
    {
        await EnsureSalonRetailOrderAccessByIdAsync(id, ct);
        return Ok(await orderService.UpdateShipmentAsync(id, request, ct));
    }

    [HttpPost("{id}/delivered")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<OrderResponse>> MarkDelivered(string id, CancellationToken ct)
    {
        await EnsureSalonRetailOrderAccessByIdAsync(id, ct);
        return Ok(await orderService.MarkDeliveredAsync(id, ct));
    }

    [HttpPost("{id}/confirm-received")]
    [EnableRateLimiting("public-writes")]
    public async Task<ActionResult<OrderResponse>> ConfirmReceived(
        string id,
        [FromQuery] string? token,
        CancellationToken ct) =>
        Ok(await orderService.ConfirmReceivedAsync(id, token, ct));

    [HttpPost("{id}/dispute")]
    [EnableRateLimiting("public-writes")]
    public async Task<ActionResult<OrderResponse>> SubmitDispute(
        string id,
        [FromBody] SubmitDisputeRequest request,
        [FromQuery] string? token,
        CancellationToken ct) =>
        Ok(await orderService.SubmitDisputeAsync(id, request, token, ct));

    private async Task<bool> SalonMayAccessRetailOpsAsync(CancellationToken ct)
    {
        if (await adminAccess.IsPlatformAdminAsync(User, ct)) return true;
        return await commerceSettings.IsRetailOrderingOnlineAsync(ct);
    }

    private async Task EnsureSalonRetailListQueryAsync(OrderKind? kind, CancellationToken ct)
    {
        if (kind != OrderKind.Retail) return;
        if (await SalonMayAccessRetailOpsAsync(ct)) return;
        throw new ForbiddenException("Đơn sản phẩm chỉ xem khi Platform Admin bật TMĐT online.");
    }

    private async Task EnsureSalonRetailOrderAccessAsync(OrderResponse order, CancellationToken ct)
    {
        if (order.Kind != OrderKind.Retail) return;
        if (await SalonMayAccessRetailOpsAsync(ct)) return;
        throw new ForbiddenException("Đơn sản phẩm chỉ xử lý khi Platform Admin bật TMĐT online.");
    }

    private async Task EnsureSalonRetailOrderAccessByIdAsync(string id, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, ct);
        await EnsureSalonRetailOrderAccessAsync(order, ct);
    }
}
using TrangTranHair.Application.DTOs;
using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> GetOrderAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderResponse>> ListOrdersAsync(
        OrderStatus? status = null,
        string? phone = null,
        string? customerId = null,
        OrderKind? kind = null,
        CancellationToken cancellationToken = default);
    Task<OrderResponse> UpdateStatusAsync(string id, OrderStatus status, CancellationToken cancellationToken = default);
    Task<OrderResponse> ConfirmPaymentAsync(string id, string? sePayTransactionId = null, CancellationToken cancellationToken = default);
    Task<OrderResponse> ApproveFulfillmentAsync(string id, CancellationToken cancellationToken = default);
    Task<OrderResponse> UpdateShipmentAsync(string id, UpdateShipmentRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> MarkDeliveredAsync(string id, CancellationToken cancellationToken = default);
    Task<OrderResponse> ConfirmReceivedAsync(string id, string? accessToken, CancellationToken cancellationToken = default);
    Task<OrderResponse> SubmitDisputeAsync(string id, SubmitDisputeRequest request, string? accessToken, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderResponse>> ListGuestOrdersAsync(string phone, CancellationToken cancellationToken = default);
    Task<int> LinkGuestOrdersAsync(string customerId, IEnumerable<string> orderIds, CancellationToken cancellationToken = default);
    Task<OrderResponse> CreateServiceInvoiceAsync(
        CreateServiceInvoiceRequest request,
        string? createdByAdminUid = null,
        CancellationToken cancellationToken = default);
    Task<OrderResponse> UpdateServiceInvoiceAsync(string id, UpdateServiceInvoiceRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderResponse>> ListServiceInvoicesAsync(
        OrderStatus? status = null,
        string? phone = null,
        string? appointmentId = null,
        CancellationToken cancellationToken = default);
    Task<RevenueSummaryResponse> GetRevenueSummaryAsync(
        DateOnly fromLocal,
        DateOnly toLocal,
        CancellationToken cancellationToken = default);
}

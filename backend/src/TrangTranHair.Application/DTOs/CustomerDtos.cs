using TrangTranHair.Domain.Enums;

namespace TrangTranHair.Application.DTOs;

public sealed record SyncCustomerRequest(
    string Name,
    string Phone,
    string? Email);

public sealed record CustomerResponse(
    string Id,
    string Name,
    string Phone,
    string? Email,
    int LoyaltyPoints,
    decimal TotalSpent,
    DateTime CreatedAt);

public sealed record AdminCustomerRequest(
    string Name,
    string? Phone,
    string Email);

public sealed record UpdateCustomerRequest(
    string Name,
    string Phone,
    string? Email);

public sealed record GuestOrderResponse(
    string Id,
    OrderKind Kind,
    string PaymentCode,
    string CustomerName,
    string CustomerPhone,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedAt);

public sealed record LinkGuestOrdersRequest(List<string> OrderIds);

public sealed record LinkGuestOrdersResponse(int Linked, int LoyaltyPoints);

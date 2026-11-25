namespace TrangTranHair.Application.DTOs;

public sealed record CommerceSettingsResponse(bool RetailOrderingOnline);

public sealed record UpdateCommerceSettingsRequest(bool RetailOrderingOnline);
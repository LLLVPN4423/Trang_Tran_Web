using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Api.Controllers;

[ApiController]
[Route("api/platform/salon-admins")]
[Authorize(Policy = "PlatformAdmin")]
public class PlatformSalonAdminsController(IAdminGrantService grantService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        Ok(await grantService.ListSalonAdminsAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Grant([FromBody] GrantSalonAdminRequest request, CancellationToken ct)
    {
        var identifier = !string.IsNullOrWhiteSpace(request.Email) ? request.Email : request.UserId;
        var resolvedUid = await grantService.GrantSalonAdminAsync(identifier ?? string.Empty, ct);
        return Ok(new
        {
            message = "Đã cấp Salon Admin. User cần đăng xuất và đăng nhập lại.",
            userId = resolvedUid,
        });
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Revoke(string userId, CancellationToken ct)
    {
        await grantService.RevokeSalonAdminAsync(userId, ct);
        return Ok(new { message = "Đã thu hồi Salon Admin.", userId });
    }
}

public sealed record GrantSalonAdminRequest(string? UserId = null, string? Email = null);

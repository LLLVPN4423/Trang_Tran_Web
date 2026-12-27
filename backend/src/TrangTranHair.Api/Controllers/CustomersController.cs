using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(
    ICustomerService customerService,
    ICurrentUserService currentUser,
    IAdminAccessService adminAccess,
    ICommerceSettingsService commerceSettings) : ControllerBase
{
    [HttpPost("sync")]
    [Authorize]
    public async Task<ActionResult<CustomerResponse>> Sync([FromBody] SyncCustomerRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(currentUser.UserId))
            return Unauthorized();

        var customer = await customerService.SyncAsync(currentUser.UserId, request, ct);
        return Ok(customer);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<CustomerResponse>> GetMe(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(currentUser.UserId))
            return Unauthorized();

        return Ok(await customerService.GetMeAsync(currentUser.UserId, ct));
    }

    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<CustomerResponse>> UpdateMe([FromBody] UpdateCustomerRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(currentUser.UserId))
            return Unauthorized();

        return Ok(await customerService.UpdateMeAsync(currentUser.UserId, request, ct));
    }

    [HttpGet]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> List(
        CancellationToken ct,
        [FromQuery] bool sync = false) =>
        Ok(await customerService.ListAsync(sync, ct));

    [HttpGet("count")]
    [Authorize(Policy = "Admin")]
    public async Task<IActionResult> Count(CancellationToken ct) =>
        Ok(new { count = await customerService.CountAsync(ct) });

    [HttpPost]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<CustomerResponse>> Create([FromBody] AdminCustomerRequest request, CancellationToken ct) =>
        Ok(await customerService.CreateByAdminAsync(request, ct));

    [HttpPut("{id}")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<CustomerResponse>> Update(string id, [FromBody] AdminCustomerRequest request, CancellationToken ct) =>
        Ok(await customerService.UpdateByAdminAsync(id, request, await adminAccess.IsPlatformAdminAsync(User, ct), ct));

    [HttpDelete("{id}")]
    [Authorize(Policy = "PlatformAdmin")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await customerService.DeleteByAdminAsync(id, ct);
        return NoContent();
    }

    [HttpGet("{id}/guest-orders")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<IReadOnlyList<GuestOrderResponse>>> GuestOrders(string id, CancellationToken ct) =>
        Ok(await customerService.GetGuestOrdersAsync(id, await MaySeeRetailAsync(ct), ct));

    [HttpPost("{id}/guest-orders")]
    [Authorize(Policy = "Admin")]
    public async Task<ActionResult<LinkGuestOrdersResponse>> LinkGuestOrders(string id, [FromBody] LinkGuestOrdersRequest request, CancellationToken ct) =>
        Ok(await customerService.LinkGuestOrdersAsync(id, request, await MaySeeRetailAsync(ct), currentUser.UserId, ct));

    // Same rule as the Orders page: Salon Admin sees product orders only while online selling is on.
    private async Task<bool> MaySeeRetailAsync(CancellationToken ct) =>
        await adminAccess.IsPlatformAdminAsync(User, ct) || await commerceSettings.IsRetailOrderingOnlineAsync(ct);
}

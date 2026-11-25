using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrangTranHair.Application.DTOs;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Api.Controllers;

[ApiController]
[Route("api/commerce-settings")]
public class CommerceSettingsController(ICommerceSettingsService commerceSettings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CommerceSettingsResponse>> Get(CancellationToken ct) =>
        Ok(await commerceSettings.GetAsync(ct));

    [HttpPut]
    [Authorize(Policy = "PlatformAdmin")]
    public async Task<ActionResult<CommerceSettingsResponse>> Update(
        [FromBody] UpdateCommerceSettingsRequest request,
        CancellationToken ct) =>
        Ok(await commerceSettings.UpdateAsync(request, ct));
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrangTranHair.Application.Interfaces;

namespace TrangTranHair.Api.Controllers;

[ApiController]
[Route("api/admin/changes")]
[Authorize(Policy = "Admin")]
public class AdminChangesController(IAdminChangeTracker tracker) : ControllerBase
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Get(CancellationToken ct) =>
        Ok(new { version = await tracker.GetVersionAsync(ct) });
}

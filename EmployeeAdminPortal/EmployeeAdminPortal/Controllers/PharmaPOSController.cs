using EmployeeAdminPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdminPortal.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PharmaPOSController : ControllerBase
{
    private readonly PharmaPOSService _pharmaPOS;

    public PharmaPOSController(PharmaPOSService pharmaPOS)
    {
        _pharmaPOS = pharmaPOS;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _pharmaPOS.GetUsersAsync();
        return Content(result, "application/json");
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSales()
    {
        var result = await _pharmaPOS.GetSalesAsync();
        return Content(result, "application/json");
    }

    [HttpGet("debug-token")]
    public async Task<IActionResult> DebugToken()
    {
        var token = await _pharmaPOS.GetRawTokenAsync();
        return Ok(new { token });
    }

}
using IMS.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IMS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public ReportsController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("daily-revenue")]
    public async Task<IActionResult> GetDailyRevenue()
    {
        var result = await _dashboardService.GetDailyRevenueAsync();
        return StatusCode(result.StatusCode, result);
    }
}


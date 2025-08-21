using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers
{

    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("api/reports")]
        [Authorize]
        public async Task<IActionResult> GetReport(
            [FromQuery] string type,
            [FromQuery] string? sortBy,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            if (string.IsNullOrWhiteSpace(type))
            {
                return BadRequest(new
                {
                    status = 400,
                    message = "Report type is required. Valid values: daily, weekly, monthly, yearly, category-summary"
                });
            }

            try
            {
                object? result = type.ToLower() switch
                {
                    "daily" => await _reportService.GetDailyReportAsync(startDate, endDate, sortBy),
                    "weekly" => await _reportService.GetWeeklyReportAsync(startDate, endDate, sortBy),
                    "monthly" => await _reportService.GetMonthlyReportAsync(startDate, endDate, sortBy),
                    "yearly" => await _reportService.GetYearlyReportAsync(startDate, endDate, sortBy),
                    "category-summary" => await _reportService.GetCategorySummaryAsync(startDate, endDate, sortBy),
                    _ => null
                };

                if (result == null)
                {
                    return BadRequest(new
                    {
                        status = 400,
                        message = "Invalid report type."
                    });
                }

                return Ok(new
                {
                    status = 200,
                    message = "Report fetched successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = 500,
                    message = "An error occurred while generating the report.",
                    error = ex.Message
                });
            }
        }
    }
}

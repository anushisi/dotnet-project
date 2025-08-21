using System;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public interface IReportRepository
    {
        Task<object> GetDailyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy);
        Task<object> GetWeeklyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy);
        Task<object> GetMonthlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy);
        Task<object> GetYearlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy);
        Task<object> GetCategorySummaryAsync(DateTime? startDate, DateTime? endDate, string? sortBy);
    }
}

using Myapp.Core.Interfaces;
using MyApp.Application.Services.Interfaces;
using MyApp.Core.Interfaces;
using System;
using System.Threading.Tasks;

namespace MyApp.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _reportRepository;

        public ReportService(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public Task<object> GetDailyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
            => _reportRepository.GetDailyReportAsync(startDate, endDate, sortBy);

        public Task<object> GetWeeklyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
            => _reportRepository.GetWeeklyReportAsync(startDate, endDate, sortBy);

        public Task<object> GetMonthlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
            => _reportRepository.GetMonthlyReportAsync(startDate, endDate, sortBy);

        public Task<object> GetYearlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
            => _reportRepository.GetYearlyReportAsync(startDate, endDate, sortBy);

        public Task<object> GetCategorySummaryAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
            => _reportRepository.GetCategorySummaryAsync(startDate, endDate, sortBy);
    }
}

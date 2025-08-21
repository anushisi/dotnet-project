using Microsoft.EntityFrameworkCore;
using Myapp.Core.Interfaces;
using Myapp.Infrastructure.Persistence;
using MyApp.Core.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ExpenseTrackerDbContext _context;

        public ReportRepository(ExpenseTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetDailyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
        {
            var date = startDate?.Date ?? DateTime.UtcNow.Date;

            var query = _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Date == date);

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "amount" => query.OrderBy(t => t.Amount),
                    "date" => query.OrderBy(t => t.Date),
                    _ => query
                };
            }

            var transactions = await query.ToListAsync();

            return new
            {
                Date = date,
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Transactions = transactions
            };
        }

        public async Task<object> GetWeeklyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
        {
            var start = startDate ?? DateTime.UtcNow.AddDays(-7);
            var end = endDate ?? DateTime.UtcNow;

            var query = _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Date >= start.Date && t.Date.Date <= end.Date);

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "amount" => query.OrderBy(t => t.Amount),
                    "date" => query.OrderBy(t => t.Date),
                    _ => query
                };
            }

            var transactions = await query.ToListAsync();

            return new
            {
                StartDate = start,
                EndDate = end,
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Transactions = transactions
            };
        }

        public async Task<object> GetMonthlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
        {
            var start = startDate ?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var end = endDate ?? DateTime.UtcNow;

            var query = _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Date >= start.Date && t.Date.Date <= end.Date);

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "amount" => query.OrderBy(t => t.Amount),
                    "date" => query.OrderBy(t => t.Date),
                    _ => query
                };
            }

            var transactions = await query.ToListAsync();

            return new
            {
                Month = start.Month,
                Year = start.Year,
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Transactions = transactions
            };
        }

        public async Task<object> GetYearlyReportAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
        {
            var start = startDate ?? new DateTime(DateTime.UtcNow.Year, 1, 1);
            var end = endDate ?? DateTime.UtcNow;

            var query = _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Date >= start.Date && t.Date.Date <= end.Date);

            if (!string.IsNullOrEmpty(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "amount" => query.OrderBy(t => t.Amount),
                    "date" => query.OrderBy(t => t.Date),
                    _ => query
                };
            }

            var transactions = await query.ToListAsync();

            return new
            {
                Year = start.Year,
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpense = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Transactions = transactions
            };
        }

        public async Task<object> GetCategorySummaryAsync(DateTime? startDate, DateTime? endDate, string? sortBy)
        {
            var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
            var end = endDate ?? DateTime.UtcNow;

            var query = _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.Date.Date >= start.Date && t.Date.Date <= end.Date);

            var grouped = await query
                .GroupBy(t => t.Category.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalIncome = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                    TotalExpense = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
                })
                .ToListAsync();

            return grouped;
        }
    }
}

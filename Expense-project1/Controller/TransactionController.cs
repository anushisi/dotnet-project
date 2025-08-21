using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Myapp.Core.Models;
using Myapp.Core.Services.Interfaces;
using MyApp.Application.DTOs;
using MyApp.Application.Services.Interfaces;
using System.Globalization;

namespace expensetrackerapi.Controllers;

[ApiController]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ICurrencyService _currencyService;
    private readonly IMapper _mapper;

    public TransactionController(
        ITransactionService transactionService,
        ICurrencyService currencyService,
        IMapper mapper)
    {
        _transactionService = transactionService;
        _currencyService = currencyService;
        _mapper = mapper;
    }

    // POST: api/transactions
    [HttpPost("api/transactions")]
    [Authorize]
    public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
    {
        if (dto.Amount <= 0 || string.IsNullOrWhiteSpace(dto.Type))
        {
            return BadRequest(new
            {
                status = 400,
                message = "Invalid transaction data"
            });
        }

        try
        {
            var model = _mapper.Map<TransactionModel>(dto);
            var created = await _transactionService.CreateTransactionAsync(model);
            var responseDto = _mapper.Map<TransactionDto>(created);

            return CreatedAtAction(nameof(GetTransactionById), new { id = responseDto.Id }, responseDto);
        }
        catch (Exception ex)
        {
            return Problem("Failed to create transaction", ex.InnerException?.Message ?? ex.Message, 500);
        }
    }

    // GET: api/transactions/{id}
    [HttpGet("api/transactions/{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetTransactionById(int id)
    {
        try
        {
            var model = await _transactionService.GetTransactionByIdAsync(id);
            if (model == null)
            {
                return NotFound(new { status = 404, message = $"Transaction with id {id} not found" });
            }

            var dto = _mapper.Map<TransactionDto>(model);
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return Problem("Failed to retrieve transaction", ex.Message, 500);
        }
    }

    // GET: api/transactions/user/{userId}
    [HttpGet("api/transactions/user/{userId:int}")]
    [Authorize]
    public async Task<IActionResult> GetTransactionsByUserId(
        int userId,
        [FromQuery] DateTime? date,
        [FromQuery] int? week,
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? sortBy
    )
    {
        try
        {
            var models = await _transactionService.GetTransactionsByUserIdAsync(userId);
            var filtered = models.AsQueryable();

            // Filtering
            if (date.HasValue)
                filtered = filtered.Where(t => t.Date.Date == date.Value.Date);

            if (week.HasValue && year.HasValue)
            {
                var calendar = CultureInfo.InvariantCulture.Calendar;
                filtered = filtered.Where(t =>
                    calendar.GetWeekOfYear(t.Date, CalendarWeekRule.FirstDay, DayOfWeek.Monday) == week &&
                    t.Date.Year == year.Value);
            }

            if (month.HasValue)
                filtered = filtered.Where(t => t.Date.Month == month.Value);

            if (year.HasValue)
                filtered = filtered.Where(t => t.Date.Year == year.Value);

            if (fromDate.HasValue && toDate.HasValue)
                filtered = filtered.Where(t => t.Date >= fromDate && t.Date <= toDate);

            // Sorting
            sortBy = sortBy?.ToLower();
            filtered = sortBy switch
            {
                "amount" => filtered.OrderBy(t => t.Amount),
                "categoryname" => filtered.OrderBy(t => t.CategoryName),
                "date" => filtered.OrderBy(t => t.Date),
                _ => filtered.OrderBy(t => t.Date) // Default sort
            };

            var dtoList = _mapper.Map<IEnumerable<TransactionDto>>(filtered.ToList());
            return Ok(dtoList);
        }
        catch (Exception ex)
        {
            return Problem("Failed to retrieve transactions", ex.Message, 500);
        }
    }

    // GET: api/transactions/currency/latest
    [HttpGet("api/transactions/currency/latest")]
    public async Task<IActionResult> GetLatestCurrencyRates()
    {
        try
        {
            var rates = await _currencyService.GetLatestRatesAsync();
            return Ok(rates);
        }
        catch (Exception ex)
        {
            return Problem("Failed to fetch currency data", ex.Message, 500);
        }
    }
}

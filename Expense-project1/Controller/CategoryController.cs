using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;
using MyApp.Application.Services.Interfaces;

namespace expensetrackerapi.Controllers;

[ApiController]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    // GET: api/categories
    [HttpGet("api/categories")]
    [Authorize]
    public IActionResult GetAllCategories()
    {
        var categories = new List<object>
        {
            new { id = 1, Name = "Freelancing", Type = "income" },
            new { id = 2, Name = "Regular Salary", Type = "income" },
            new { id = 3, Name = "Business Income", Type = "income" },
            new { id = 4, Name = "Investment Return", Type = "income" },
            new { id = 5, Name = "Rental Income", Type = "income" },
            new { id = 6, Name = "Interest Income", Type = "income" },
            new { id = 7, Name = "Gifts Received", Type = "income" },
            new { id = 8, Name = "Bonus", Type = "income" },
            new { id = 9, Name = "Refunds", Type = "income" },
            new { id = 10, Name = "Others", Type = "income" },
            new { id = 11, Name = "Mobile Recharge", Type = "expense" },
            new { id = 12, Name = "Electricity Bill", Type = "expense" },
            new { id = 13, Name = "Water Bill", Type = "expense" },
            new { id = 14, Name = "Groceries", Type = "expense" },
            new { id = 15, Name = "Internet Bill", Type = "expense" },
            new { id = 16, Name = "Dining Out", Type = "expense" },
            new { id = 17, Name = "Fuel", Type = "expense" },
            new { id = 18, Name = "Travel", Type = "expense" },
            new { id = 19, Name = "Shopping", Type = "expense" },
            new { id = 20, Name = "House Rent", Type = "expense" },
            new { id = 21, Name = "Loan EMI", Type = "expense" },
            new { id = 22, Name = "Insurance Premium", Type = "expense" },
            new { id = 23, Name = "Entertainment", Type = "expense" },
            new { id = 24, Name = "Health & Medicine", Type = "expense" },
            new { id = 25, Name = "Education", Type = "expense" },
            new { id = 26, Name = "Subscription Services", Type = "expense" },
            new { id = 27, Name = "Donations", Type = "expense" },
            new { id = 28, Name = "Credit Card Payment", Type = "expense" },
            new { id = 29, Name = "Pet Care", Type = "expense" },
            new { id = 30, Name = "Others", Type = "expense" }
        };

        return Ok(new
        {
            status = 200,
            message = "Successfully fetched categories",
            data = categories
        });
    }

    // POST: api/categories
    [HttpPost("api/categories")]
    [Authorize]
    public async Task<IActionResult> AddCategory([FromBody] Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name) || string.IsNullOrWhiteSpace(category.Type))
        {
            return BadRequest(new
            {
                status = 400,
                message = "Invalid input"
            });
        }

        var categoryModel = _mapper.Map<CategoryModel>(category);
        var created = await _categoryService.AddCategoryAsync(categoryModel);

        return Ok(new
        {
            status = 200,
            message = "Category added successfully",
            data = created
        });
    }
}

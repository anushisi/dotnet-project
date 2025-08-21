using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Myapp.Core.Interfaces;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;
using Myapp.Infrastructure.Persistence;

namespace Myapp.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ExpenseTrackerDbContext _context;
        private readonly IMapper _mapper;

        public CategoryRepository(ExpenseTrackerDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryModel>> GetAllAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return _mapper.Map<IEnumerable<CategoryModel>>(categories);
        }

        public async Task<CategoryModel> AddAsync(CategoryModel categoryModel)
        {
            var entity = _mapper.Map<Category>(categoryModel);
            await _context.Categories.AddAsync(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<CategoryModel>(entity);
        }
    }
}

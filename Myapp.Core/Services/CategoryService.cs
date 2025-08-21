using MyApp.Application.Services.Interfaces;
using Myapp.Core.Models;
using Myapp.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryModel>> GetAllCategoriesAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<CategoryModel> AddCategoryAsync(CategoryModel category)
        {
            return await _categoryRepository.AddAsync(category);
        }
    }
}

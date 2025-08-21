using Myapp.Core.Models;
//using Myapp.Infrastructure.Entities;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace Myapp.Core.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<CategoryModel>> GetAllAsync();
        Task<CategoryModel> AddAsync(CategoryModel category);
    }
}

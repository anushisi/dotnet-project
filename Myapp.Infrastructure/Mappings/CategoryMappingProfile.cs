using AutoMapper;
using Myapp.Infrastructure.Entities;
using Myapp.Core.Models;
using MyApp.Dto.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Myapp.Infrastructure.Mappings
{
    public class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<CategoryDTO, CategoryModel>().ReverseMap();
            CreateMap<CategoryModel, Category>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();
        }
    }
}

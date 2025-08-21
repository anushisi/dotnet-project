using AutoMapper;
using MyApp.Application.DTOs;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;

namespace Myapp.Infrastructure.Mappings
{
    public class TransactionMappingProfile : Profile
    {
        public TransactionMappingProfile()
        {
            // DTO <-> Model
            CreateMap<CreateTransactionDto, TransactionModel>();
            CreateMap<TransactionModel, TransactionDto>().ReverseMap();

            // Model <-> Entity
            CreateMap<TransactionModel, Transaction>().ReverseMap();


            // Add these mappings for nested objects
            CreateMap<User, UserModel>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();

        }
    }
}




using AutoMapper;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;
using MyApp.Dto.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Myapp.Infrastructure.Mappings
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<UserDTO, UserModel>().ReverseMap();
            CreateMap<UserModel, UserModel>().ReverseMap();
            CreateMap<User, UserModel>().ReverseMap();
        }
    }
}

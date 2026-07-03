using AutoMapper;
using UserService.Models;

namespace UserService.DTOs
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserRequest>();
            CreateMap<UserRequest, User>();

            CreateMap<User, UserLogin>();
            CreateMap<UserLogin, User>();
        }
    }
}

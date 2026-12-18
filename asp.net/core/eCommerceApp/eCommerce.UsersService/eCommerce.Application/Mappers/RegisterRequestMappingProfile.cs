using AutoMapper;
using eCommerce.Application.DTO;
using eCommerce.Domain.Entities;

namespace eCommerce.Application.Mappers;

public class RegisterRequestMappingProfile : Profile
{
    public RegisterRequestMappingProfile()
    {
        CreateMap<RegisterRequest, ApplicationUser>()
               .ForMember(dest =>
                   dest.UserName, options => options.MapFrom(src => src.UserName))
               .ForMember(dest =>
                   dest.Gender, options => options.MapFrom(src => src.Gender));
    }
}

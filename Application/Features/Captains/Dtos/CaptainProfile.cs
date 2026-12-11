using Application.Features.Auth.Dtos;

namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainProfile : Profile
    {
        public CaptainProfile()
        {
            CreateMap<ApplicationUser, UserDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.AvatarUrl, opt => opt.MapFrom(src => src.ProfilePicture))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.BirthDate));

            CreateMap<Captain, CaptainProfileDto>()
                .ForMember(dest => dest.VerificationStatus, opt => opt.MapFrom(src => src.AccountStatus));
        }
    }
}
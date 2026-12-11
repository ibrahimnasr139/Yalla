using Application.Features.Auth.Dtos;
using Application.Features.Captains.Commands.UpdateCaptainProfile;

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
            
            CreateMap<UpdateCaptainProfileCommand, ApplicationUser>()
                .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.AvatarUrl))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
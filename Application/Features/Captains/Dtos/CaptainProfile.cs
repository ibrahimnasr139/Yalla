using Application.Features.Auth.Dtos;
using Application.Features.Captains.Commands.UpdateCaptainProfile;
using Application.Features.Captains.Commands.UploadCaptainDocument;
using Application.Features.Captains.Commands.UploadCaptainVehiclePhotos;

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

            CreateMap<Captain, CaptainProfileDto>();

            CreateMap<UpdateCaptainProfileCommand, ApplicationUser>()
                .ForMember(dest => dest.ProfilePicture, opt => opt.MapFrom(src => src.AvatarUrl))
                .ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.NormalizedEmail, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Captain, CaptainVerificationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.VerificationStatus))
                .ForMember(dest => dest.CanGoOnline, opt => opt.MapFrom(src => src.IsVerified))
                .ForMember(dest => dest.FinancialRestriction, opt => opt.MapFrom(src => src.FinancialRestrictionReason))
                .ForMember(dest => dest.RequiredDocuments, opt => opt.MapFrom(src => src.Documents.Where(d =>
                    !src.Documents.Any(replacement => replacement.ReplacesDocumentId == d.Id))))
                .ForMember(dest => dest.Vehicle, opt => opt.MapFrom(src => src.Vehicle));

            CreateMap<CaptainDocument, RequiredDocumentDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.DocumentType))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.VerificationStatus));

            CreateMap<CaptainVehicle, VehicleVerificationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.VerificationStatus))
                 .ForMember(dest => dest.Photos, opt => opt.MapFrom(src => src.Photos.Where(p =>
                    !src.Photos.Any(replacement => replacement.ReplacesPhotoId == p.Id))));

            CreateMap<CaptainVehiclePhoto, VehiclePhotoVerificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.PhotoType))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.VerificationStatus));

            CreateMap<CaptainVehicle, CaptainVehicleDetailsDto>();

            CreateMap<UploadCaptainDocumentCommand, CaptainDocument>()
                .ForMember(dest => dest.CaptainId, opt => opt.Ignore())
                .ForMember(dest => dest.VehicleId, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentNumberEncrypted, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentNumberLast4, opt => opt.Ignore())
                .ForMember(dest => dest.Files, opt => opt.MapFrom(src => src.Files));

            CreateMap<CaptainDocumentFileDto, CaptainDocumentFile>()
                .ForMember(dest => dest.FileUploadId, opt => opt.MapFrom(src => src.FileId));

            CreateMap<UploadCaptainVehiclePhotosCommand, CaptainVehiclePhoto>()
                .ForMember(dest => dest.FileUploadId, opt => opt.MapFrom(src => src.FileId));
        }
    }
}
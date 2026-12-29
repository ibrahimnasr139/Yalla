using Application.Features.Notifications.Commands.CreateDeviceToken;
using Application.Features.Notifications.Commands.UpdateNotificationSettings;

namespace Application.Features.Notifications.Dtos
{
    public sealed class NotificationsProfile : Profile
    {
        public NotificationsProfile()
        {
            CreateMap<CreateDeviceTokenCommand, DevicePushToken>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.DeviceId, opt => opt.MapFrom(src => src.Device.DeviceId))
                .ForMember(dest => dest.DeviceName, opt => opt.MapFrom(src => src.Device.DeviceName))
                .ForMember(dest => dest.DeviceModel, opt => opt.MapFrom(src => src.Device.DeviceModel))
                .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Device.Platform));

            CreateMap<Notification, NotificationItemDto>();

            CreateMap<NotificationSetting, NotificationSettingsDto>();

            CreateMap<UpdateNotificationSettingsCommand, NotificationSetting>();
        }
    }
}
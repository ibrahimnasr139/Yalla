using Application.Features.Orders.Commands.CreateParcelOrder;
using Application.Features.Orders.Commands.CreateStoreOrder;

namespace Application.Features.Orders.Dtos
{
    public sealed class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<CreatParcelOrderCommand, Order>()
                .ForMember(dest => dest.PassengerId, opt => opt.Ignore())
                .ForMember(dest => dest.Payments, opt => opt.Ignore())
                .ForMember(dest => dest.PickupLabel, opt => opt.MapFrom(src => src.Pickup.Label))
                .ForMember(dest => dest.PickupLatitude, opt => opt.MapFrom(src => src.Pickup.Location.Latitude))
                .ForMember(dest => dest.PickupLongitude, opt => opt.MapFrom(src => src.Pickup.Location.Longitude))
                .ForMember(dest => dest.DestinationLabel, opt => opt.MapFrom(src => src.Destination.Label))
                .ForMember(dest => dest.DestinationLatitude, opt => opt.MapFrom(src => src.Destination.Location.Latitude))
                .ForMember(dest => dest.DestinationLongitude, opt => opt.MapFrom(src => src.Destination.Location.Longitude));

            CreateMap<CreatParcelOrderCommand, ParcelOrder>()
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender.Name))
                .ForMember(dest => dest.SenderPhone, opt => opt.MapFrom(src => src.Sender.Phone))
                .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => src.Receiver.Name))
                .ForMember(dest => dest.ReceiverPhone, opt => opt.MapFrom(src => src.Receiver.Phone))
                .ForMember(dest => dest.PackageType, opt => opt.MapFrom(src => src.Package.Type))
                .ForMember(dest => dest.PackageSize, opt => opt.MapFrom(src => src.Package.Size))
                .ForMember(dest => dest.PackageDescription, opt => opt.MapFrom(src => src.Package.Description))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Package.Quantity))
                .ForMember(dest => dest.IsFragile, opt => opt.MapFrom(src => src.Package.IsFragile))
                .ForMember(dest => dest.DeclaredValuePiastres, opt => opt.MapFrom(src => src.Package.DeclaredValuePiastres));

            CreateMap<CreateStoreOrderCommand, Order>()
                .ForMember(dest => dest.PassengerId, opt => opt.Ignore())
                .ForMember(dest => dest.Payments, opt => opt.Ignore())
                .ForMember(dest => dest.PickupLabel, opt => opt.MapFrom(src => src.Pickup.Label))
                .ForMember(dest => dest.PickupLatitude, opt => opt.MapFrom(src => src.Pickup.Location.Latitude))
                .ForMember(dest => dest.PickupLongitude, opt => opt.MapFrom(src => src.Pickup.Location.Longitude))
                .ForMember(dest => dest.DestinationLabel, opt => opt.MapFrom(src => src.Destination.Label))
                .ForMember(dest => dest.DestinationLatitude, opt => opt.MapFrom(src => src.Destination.Location.Latitude))
                .ForMember(dest => dest.DestinationLongitude, opt => opt.MapFrom(src => src.Destination.Location.Longitude));

            CreateMap<CreateStoreOrderCommand, StoreDeliveryOrder>()
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.StoreId, opt => opt.Ignore())
                .ForMember(dest => dest.DeliveryItems, opt => opt.Ignore())
                .ForMember(dest => dest.ItemsSubtotalPiastres, opt => opt.MapFrom(src => src.ExpectedTotalPiastres))
                .ForMember(dest => dest.DeliveryItems, opt => opt.MapFrom(src => src.Items));

            CreateMap<DeliveryItemDto, DeliveryItem>();
        }
    }
}
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Commands.CreateParcelOrder;
using Application.Features.Orders.Commands.CreateRideOrder;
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

            CreateMap<CreateRideOrderCommand, Order>()
               .ForMember(dest => dest.PassengerId, opt => opt.Ignore())
               .ForMember(dest => dest.PickupLabel, opt => opt.MapFrom(src => src.Pickup.Label))
               .ForMember(dest => dest.PickupLatitude, opt => opt.MapFrom(src => src.Pickup.Location.Latitude))
               .ForMember(dest => dest.PickupLongitude, opt => opt.MapFrom(src => src.Pickup.Location.Longitude))
               .ForMember(dest => dest.DestinationLabel, opt => opt.MapFrom(src => src.Destination.Label))
               .ForMember(dest => dest.DestinationLatitude, opt => opt.MapFrom(src => src.Destination.Location.Latitude))
               .ForMember(dest => dest.DestinationLongitude, opt => opt.MapFrom(src => src.Destination.Location.Longitude));

            CreateMap<CreateRideOrderCommand, RideOrder>()
                .ForMember(dest => dest.OrderId, opt => opt.Ignore());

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

            CreateMap<OrderCaptainOffer, OpenOfferDto>()
                .ForMember(d => d.OfferId, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.OrderId, opt => opt.MapFrom(s => s.OrderId))
                .ForMember(d => d.OrderNumber, opt => opt.MapFrom(s => s.Order.OrderNumber))
                .ForMember(d => d.ServiceType, opt => opt.MapFrom(s => s.Order.ServiceType.ToString().ToUpperInvariant()))
                .ForMember(d => d.Pickup, opt => opt.MapFrom(s => new PickupDto
                {
                    Label = s.Order.PickupLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = s.Order.PickupLatitude,
                        Longitude = s.Order.PickupLongitude
                    }
                }))
                .ForMember(d => d.Destination, opt => opt.MapFrom(s => new PickupDto
                {
                    Label = s.Order.DestinationLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = s.Order.DestinationLatitude,
                        Longitude = s.Order.DestinationLongitude
                    }
                }))
                .ForMember(d => d.TripDistanceMeters, opt => opt.MapFrom(s => s.Order.EstimatedDistanceMeters))
                .ForMember(d => d.TripDurationSeconds, opt => opt.MapFrom(s => s.Order.EstimatedDurationSeconds))
                .ForMember(d => d.Pricing, opt => opt.MapFrom(s => new PricingDto
                {
                    FarePiastres = s.PassengerOfferedFarePiastres,
                    EstimatedCaptainNetPiastres =
                        s.PassengerOfferedFarePiastres -
                        (int)Math.Round(s.PassengerOfferedFarePiastres * 0.15m, MidpointRounding.AwayFromZero)
                }))
                .ForMember(d => d.ExpiresAt, opt => opt.MapFrom(s => s.ExpiresAt))
                .ForMember(d => d.PickupDistanceMeters, opt => opt.Ignore())
                .ForMember(d => d.PickupEtaSeconds, opt => opt.Ignore())
                .ForMember(d => d.Details, opt => opt.Ignore());

            CreateMap<StoreDeliveryOrder, OfferDetailsDto>()
                .ForMember(d => d.StoreName, opt => opt.MapFrom(s => s.StoreNameSnapshot))
                .ForMember(d => d.Items, opt => opt.MapFrom(s => s.DeliveryItems))
                .ForMember(d => d.Source, opt => opt.MapFrom(s => s.Source.ToString().ToUpperInvariant()))
                .ForMember(d => d.EstimatedItemsAmountPiastres, opt => opt.MapFrom(s => s.ItemsSubtotalPiastres))
                .ForMember(d => d.CustomerInstructions, opt => opt.MapFrom(s => s.CustomerInstructions));

            CreateMap<DeliveryItem, OfferDeliveryItemDto>();

            CreateMap<ParcelOrder, OfferDetailsDto>()
                .ForMember(d => d.Description, opt => opt.MapFrom(s => s.PackageDescription));

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.ServiceType == ServiceType.PARCEL ? "توصيل طلبيه" :
                    src.ServiceType == ServiceType.STORE_DELIVERY ? "توصيل اوردر" : src.ServiceType == ServiceType.RIDE ? "مشوار" : "غير معرف"))
                .ForMember(dest => dest.Store, opt => opt.MapFrom(src => src.ServiceType == ServiceType.STORE_DELIVERY ? src.StoreDeliveryOrder!.StoreNameSnapshot : null))
                .ForMember(dest => dest.Pickup, opt => opt.MapFrom(src => new PickupDto
                {
                    Label = src.PickupLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = src.PickupLatitude,
                        Longitude = src.PickupLongitude
                    }
                }))
                .ForMember(dest => dest.Destination, opt => opt.MapFrom(src => new PickupDto
                {
                    Label = src.DestinationLabel,
                    Location = new GooglePlaceLocationDto
                    {
                        Latitude = src.DestinationLatitude,
                        Longitude = src.DestinationLongitude
                    }
                }))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.ServiceType == ServiceType.STORE_DELIVERY ? src.StoreDeliveryOrder!.DeliveryItems
                    .Select(item => new DeliveryItemDto
                    {
                        Name = item.Name,
                        Unit = item.Unit,
                        Quantity = item.Quantity
                    }).ToList() : null)
                )
                .ForMember(dest => dest.DeliveryReceipt, opt => opt.MapFrom(src => src.ServiceType == ServiceType.STORE_DELIVERY ? src.StoreDeliveryOrder!.DeliveryReceipts
                    .Select(receipt => new DeliveryReceiptDto
                    {
                        Id = receipt.Id,
                        FileUploadId = receipt.FileUploadId,
                        AmountPiastres = receipt.AmountPiastres,
                        Url = receipt.FileUpload.Url,
                        PurchasedAt = receipt.PurchasedAt,
                        UploadedAt = receipt.FileUpload.CreatedAt
                    })
                    .FirstOrDefault() : null)
                )

               .ForMember(dest => dest.Captain, opt => opt.MapFrom(src => src.OrderAssignments
                    .Select(oa => new CaptainDto
                    {
                        Id = oa.CaptainId,
                        Name = $"{oa.Captain.User.FirstName} {oa.Captain.User.LastName}",
                        Plate = oa.Captain.Vehicle.PlateNumber!,
                        Vehicle = oa.Captain.Vehicle.Model
                    }).FirstOrDefault())
               )
            .ForMember(dest => dest.Payments, opt => opt.MapFrom(src => src.Payments))
            .ForMember(dest => dest.MyRating, opt => opt.MapFrom(src => src.OrderRating != null ? src.OrderRating.Stars : 0))
            .ForMember(dest => dest.CanRate, opt => opt.MapFrom(src => src.Status == OrderStatus.COMPLETED))
            .ForMember(dest => dest.CanReorder, opt => opt.MapFrom(src => src.Status == OrderStatus.COMPLETED))
            .ForMember(dest => dest.Fare, opt => opt.Ignore());

            CreateMap<OrderPayment, OrderPaymentDto>();
        }
    }
}
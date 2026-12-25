using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Captains.Dtos;
using Application.Features.Orders.Dtos;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderCaptainOfferRepository : IOrderCaptainOfferRepository
    {
        private readonly AppDbContext _context;
        public OrderCaptainOfferRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<OpenOfferDto>> GetOpenOffersByCaptainIdAsync(Guid captainId, CancellationToken cancellationToken)
        {
            //var openOffers = await _context.OrderCaptainOffers
            //    .Where(o => o.CaptainId == captainId && o.Status == CaptainOfferStatus.WAITING && o.ExpiresAt > DateTime.UtcNow)
            //    .Select(o => new OpenOfferDto
            //    {
            //        OfferId = o.Id,
            //        OrderId = o.OrderId,
            //        OrderNumber = o.Order.OrderNumber,
            //        ServiceType = o.Order.ServiceType,
            //        Pickup = new PickupDto
            //        {
            //            Label = o.Order.PickupLabel,
            //            Location = new GooglePlaceLocationDto
            //            {
            //                Latitude = o.Order.PickupLatitude,
            //                Longitude = o.Order.PickupLongitude
            //            }
            //        },
            //        Destination = new PickupDto
            //        {
            //            Label = o.Order.DestinationLabel,
            //            Location = new GooglePlaceLocationDto
            //            {
            //                Latitude = o.Order.DestinationLatitude,
            //                Longitude = o.Order.DestinationLongitude
            //            }
            //        },
            //        TripDistanceMeters = o.Order.EstimatedDistanceMeters,
            //        TripDurationSeconds = o.Order.EstimatedDurationSeconds,
            //        Pricing = new PricingDto
            //        {
            //            FarePiastres = o.PassengerOfferedFarePiastres,
            //            EstimatedCaptainNetPiastres = o.PassengerOfferedFarePiastres - (int)Math.Round(o.PassengerOfferedFarePiastres * 0.15m, MidpointRounding.AwayFromZero),
            //            CanCounter = o.Order.ServiceType == ServiceType.RIDE,
            //            MinCounterFarePiastres = o.PassengerOfferedFarePiastres * 80 / 100,
            //            MaxCounterFarePiastres = o.PassengerOfferedFarePiastres * 120 / 100
            //        },
            //        ExpiresAt = o.ExpiresAt,
            //        Details = o.Order.ServiceType switch
            //        {
            //            ServiceType.RIDE => new OfferDetailsDto
            //            {
            //                VehicleType = o.Captain.Vehicle!.Type,
            //                PassengerNote = o.Order.RideOrder!.PassengerNote
            //            },
            //            ServiceType.PARCEL => new OfferDetailsDto
            //            {
            //                PackageType = o.Order.ParcelOrder!.PackageType,
            //                PackageSize = o.Order.ParcelOrder.PackageSize,
            //                Description = o.Order.ParcelOrder.PackageDescription,
            //                Quantity = o.Order.ParcelOrder.Quantity,
            //                IsFragile = o.Order.ParcelOrder.IsFragile,
            //                DeclaredValuePiastres = o.Order.ParcelOrder.DeclaredValuePiastres,
            //                PaidBy = o.Order.ParcelOrder.PaidBy,
            //                DeliveryNotes = o.Order.ParcelOrder.DeliveryNotes
            //            },
            //            ServiceType.STORE_DELIVERY => new OfferDetailsDto
            //            {
            //                StoreName = o.Order.StoreDeliveryOrder!.StoreNameSnapshot,
            //                Items = o.Order.StoreDeliveryOrder.DeliveryItems
            //                    .Select(item => new OfferDeliveryItemDto
            //                    {
            //                        Name = item.Name,
            //                        Quantity = item.Quantity,
            //                        Unit = item.Unit,
            //                        Details = item.Details
            //                    }).ToList(),
            //                Source = o.Order.StoreDeliveryOrder!.Source,
            //                EstimatedItemsAmountPiastres = o.Order.StoreDeliveryOrder!.ItemsSubtotalPiastres,
            //                CustomerInstructions = o.Order.StoreDeliveryOrder.CustomerInstructions
            //            },
            //            _ => null!
            //        }
            //    }).ToListAsync(cancellationToken);
            //return openOffers;





    
            var openOffers = await _context.OrderCaptainOffers
                .Where(o =>
                    o.CaptainId == captainId &&
                    o.Status == CaptainOfferStatus.WAITING &&
                    o.ExpiresAt > DateTime.UtcNow)
                .Select(o => new OpenOfferDto
                {
                    OfferId = o.Id,
                    OrderId = o.OrderId,
                    OrderNumber = o.Order.OrderNumber,
                    ServiceType = o.Order.ServiceType,

                    Pickup = new PickupDto
                    {
                        Label = o.Order.PickupLabel,
                        Location = new GooglePlaceLocationDto
                        {
                            Latitude = o.Order.PickupLatitude,
                            Longitude = o.Order.PickupLongitude
                        }
                    },

                    Destination = new PickupDto
                    {
                        Label = o.Order.DestinationLabel,
                        Location = new GooglePlaceLocationDto
                        {
                            Latitude = o.Order.DestinationLatitude,
                            Longitude = o.Order.DestinationLongitude
                        }
                    },

                    TripDistanceMeters = o.Order.EstimatedDistanceMeters,
                    TripDurationSeconds = o.Order.EstimatedDurationSeconds,

                    Pricing = new PricingDto
                    {
                        FarePiastres = o.PassengerOfferedFarePiastres,

                        EstimatedCaptainNetPiastres =
                            o.PassengerOfferedFarePiastres -
                            (int)Math.Round(
                                o.PassengerOfferedFarePiastres * 0.15m,
                                MidpointRounding.AwayFromZero),

                        CanCounter = o.Order.ServiceType == ServiceType.RIDE,

                        MinCounterFarePiastres = null,
                        MaxCounterFarePiastres = null
                    },

                    ExpiresAt = o.ExpiresAt,

                    Details = o.Order.ServiceType == ServiceType.RIDE
                        ? new OfferDetailsDto
                        {
                            VehicleType = o.Captain.Vehicle!.Type,
                            PassengerNote = o.Order.RideOrder!.PassengerNote
                        }
                        : o.Order.ServiceType == ServiceType.PARCEL
                            ? new OfferDetailsDto
                            {
                                PackageType = o.Order.ParcelOrder!.PackageType,
                                PackageSize = o.Order.ParcelOrder!.PackageSize,
                                Description = o.Order.ParcelOrder!.PackageDescription,
                                Quantity = o.Order.ParcelOrder!.Quantity,
                                IsFragile = o.Order.ParcelOrder!.IsFragile,
                                DeclaredValuePiastres = o.Order.ParcelOrder!.DeclaredValuePiastres,
                                PaidBy = o.Order.ParcelOrder!.PaidBy,
                                DeliveryNotes = o.Order.ParcelOrder!.DeliveryNotes
                            }
                            : o.Order.ServiceType == ServiceType.STORE_DELIVERY
                                ? new OfferDetailsDto
                                {
                                    StoreName = o.Order.StoreDeliveryOrder!.StoreNameSnapshot,

                                    Items = o.Order.StoreDeliveryOrder.DeliveryItems
                                        .Select(item => new OfferDeliveryItemDto
                                        {
                                            Name = item.Name,
                                            Quantity = item.Quantity,
                                            Unit = item.Unit,
                                            Details = item.Details
                                        }).ToList(),

                                    Source = o.Order.StoreDeliveryOrder!.Source,

                                    EstimatedItemsAmountPiastres =
                                        o.Order.StoreDeliveryOrder!.ItemsSubtotalPiastres,

                                    CustomerInstructions =
                                        o.Order.StoreDeliveryOrder.CustomerInstructions
                                }
                                : null!
                })
                .ToListAsync(cancellationToken);

            return openOffers;
        }
    }
}
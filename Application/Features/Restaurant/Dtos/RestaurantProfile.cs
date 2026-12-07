namespace Application.Features.Restaurant.Dtos
{
    public sealed class RestaurantProfile : Profile
    {
        public RestaurantProfile()
        {
            CreateMap<Store, RestaurantMenuDto>()
                .ForMember(dest => dest.RestaurantId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(src => src.Menu!.MenuCategories.OrderBy(category => category.SortOrder)))
                .ForMember(dest => dest.Offers, opt => opt.MapFrom(src => src.Offers
                    .Where(offer => offer.IsActive && offer.StartAt <= DateTimeOffset.UtcNow &&
                        (offer.EndAt == null || offer.EndAt > DateTimeOffset.UtcNow))
                    .OrderBy(offer => offer.StartAt)));

            CreateMap<MenuCategory, MenuCategoryDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.MenuItems.Where(item => item.IsActive).OrderBy(item => item.SortOrder)));

            CreateMap<MenuItem, MenuItemDto>()
               .ForMember(dest => dest.PricePiastres, opt => opt.MapFrom(src => src.BasePricePiastres))
               .ForMember(dest => dest.OptionGroups, opt => opt.MapFrom(src => src.MenuOptionGroups.OrderBy(og => og.SortOrder)))
               .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.ItemDiscounts
                           .Where(discount => discount.IsActive && discount.StartAt <= DateTimeOffset.UtcNow &&
                                (discount.EndAt == null || discount.EndAt > DateTimeOffset.UtcNow))
                           .OrderByDescending(discount => discount.StartAt)
                           .Select(discount => new DiscountItemDto
                           {
                               Type = discount.DiscountType,
                               Value = discount.DiscountValue,
                               EndAt = discount.EndAt,
                               DiscountedPricePiastres = discount.DiscountType == DiscountType.PERCENTAGE
                                       ? (int)(src.BasePricePiastres * (100m - discount.DiscountValue) / 100m)
                                       : (int)Math.Max(0m, src.BasePricePiastres - discount.DiscountValue)
                           })
                           .FirstOrDefault())
                );

            CreateMap<MenuOptionGroup, OptionGroupDto>()
                .ForMember(dest => dest.Options, opt => opt.MapFrom(src => src.MenuOptions.OrderBy(option => option.SortOrder)));

            CreateMap<MenuOption, OptionItemDto>();


            CreateMap<Offer, MenuOfferDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OfferItems));

            CreateMap<OfferItem, OfferItemDto>();

        }
    }
}
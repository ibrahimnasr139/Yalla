using Domain.Enums;

namespace Infrastructure.Seeders
{
    public sealed class Seeder : ISeeder
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private static readonly string[] Roles = [nameof(Role.ADMIN), nameof(Role.PASSENGER), nameof(Role.CAPTAIN)];

        public Seeder(AppDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }
        public async Task SeedAsync()
        {
            await SeedRolesAsync();
            //await SeedRestaurantsAsync();
        }

        private async Task SeedRolesAsync()
        {
            foreach (var roleName in Roles)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        //private async Task SeedRestaurantsAsync()
        //{
        //    var restaurants = GetRestaurants();

        //    var existingPlaceIds = await _context.Restaurants.Select(x => x.GooglePlaceId).ToHashSetAsync();

        //    var newRestaurants = restaurants.Where(x => !existingPlaceIds.Contains(x.GooglePlaceId)).ToList();

        //    if (newRestaurants.Count == 0)
        //        return;

        //    await _context.Restaurants.AddRangeAsync(newRestaurants);
        //    await _context.SaveChangesAsync();
        //}
        //private static List<Restaurant> GetRestaurants()
        //{
        //    var now = DateTimeOffset.UtcNow;

        //    var burger = new MenuItem
        //    {
        //        Name = "Classic Burger",
        //        Description = "Beef burger with cheese and lettuce",
        //        Price = 120m,
        //        IsAvailable = true,
        //        DisplayOrder = 1
        //    };

        //    var chickenBurger = new MenuItem
        //    {
        //        Name = "Chicken Burger",
        //        Description = "Crispy chicken burger",
        //        Price = 100m,
        //        IsAvailable = true,
        //        DisplayOrder = 2
        //    };

        //    var pizza = new MenuItem
        //    {
        //        Name = "Margherita Pizza",
        //        Description = "Tomato sauce and mozzarella",
        //        Price = 150m,
        //        IsAvailable = true,
        //        DisplayOrder = 1,

        //        MenuItemDiscounts =
        //        [
        //            new MenuItemDiscount
        //            {
        //                DiscountType = DiscountType.PERCENTAGE,
        //                DiscountValue = 20m,
        //                IsActive = true,
        //                StartAt = now,
        //                EndAt = now.AddDays(7)
        //            }
        //        ]
        //    };

        //    return new List<Restaurant>
        //    {
        //        new Restaurant
        //        {
        //            GooglePlaceId = "ChIJN1t_tDeuEmsRUsoyG83frY4",
        //            Name = "Restaurant 1",
        //            IsActive = true,
        //            Menu = new Menu
        //            {
        //                Name = "Main Menu",
        //                IsActive = true,
        //                MenuCategories = new List<MenuCategory>
        //                {
        //                    new MenuCategory
        //                    {
        //                        Name = "Burgers",
        //                        Description = "Burger meals",
        //                        DisplayOrder = 1,
        //                        IsActive = true,
        //                        MenuItems = new List<MenuItem>
        //                        {
        //                            burger,
        //                            chickenBurger
        //                        }
        //                    },
        //                    new MenuCategory
        //                    {
        //                        Name = "Pizza",
        //                        Description = "Fresh pizza",
        //                        DisplayOrder = 2,
        //                        IsActive = true,
        //                        MenuItems = new List<MenuItem>
        //                        {
        //                            pizza
        //                        }
        //                    }
        //                }
        //            },
        //            Offers = new List<Offer>
        //            {
        //                new Offer
        //                {
        //                    Name = "Buy 1 Get 1 Free",
        //                    Description = "Buy one classic burger and get another one free",
        //                    OfferType = OfferType.BUYONEGETONE,
        //                    IsActive = true,
        //                    StartAt = now,
        //                    EndAt = now.AddDays(7),
        //                    OfferItems = new List<OfferItem>
        //                    {
        //                        new OfferItem
        //                        {
        //                            Quantity = 1,
        //                            Role = OfferItemRole.QUALIFYING,
        //                            MenuItem = burger
        //                        },
        //                        new OfferItem
        //                        {
        //                            Quantity = 1,
        //                            Role = OfferItemRole.REWARD,
        //                            RewardDiscountType = (int)DiscountType.PERCENTAGE,
        //                            RewardDiscountValue = 100m,
        //                            MenuItem = burger
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    };
        //}
    }
}
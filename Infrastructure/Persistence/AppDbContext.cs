using Domain.Abstractions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        internal DbSet<RefreshToken> RefreshTokens { get; set; }
        internal DbSet<Passenger> Passengers { get; set; }
        internal DbSet<DevicePushToken> DevicePushTokens { get; set; }
        internal DbSet<Restaurant> Restaurants { get; set; }
        internal DbSet<Menu> Menus { get; set; }
        internal DbSet<MenuCategory> MenuCategories { get; set; }
        internal DbSet<MenuItem> MenuItems { get; set; }
        internal DbSet<MenuItemDiscount> MenuItemDiscounts { get; set; }
        internal DbSet<Offer> Offers { get; set; }
        internal DbSet<OfferItem> OfferItems { get; set; }
        internal DbSet<Cart> Carts { get; set; }
        internal DbSet<CartItem> CartItems { get; set; }
        internal DbSet<Order> Orders { get; set; }
        internal DbSet<OrderItem> OrderItems { get; set; }
        internal DbSet<OrderOffer> OrderOffers { get; set; }
        internal DbSet<OrderOfferItem> OrderOfferItems { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasSequence<long>("order_numbers_seq")
                        .StartsAt(1000)
                        .IncrementsBy(1);

            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        override public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries().Where(e => e.Entity is IAuditable && e.State == EntityState.Modified);
            foreach (var entityEntry in entries)
                ((IAuditable)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
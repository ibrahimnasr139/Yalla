using Domain.Abstractions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        internal DbSet<RefreshToken> RefreshTokens { get; set; }
        internal DbSet<Passenger> Passengers { get; set; }
        internal DbSet<Captain> Captains { get; set; }
        internal DbSet<CaptainVehicle> CaptainVehicles { get; set; }
        internal DbSet<CaptainLocation> CaptainLocations { get; set; }
        internal DbSet<CaptainVehiclePhoto> CaptainVehiclePhotos { get; set; }
        internal DbSet<CaptainDocument> CaptainDocuments { get; set; }
        internal DbSet<CaptainDocumentFile> CaptainDocumentFiles { get; set; }
        internal DbSet<DevicePushToken> DevicePushTokens { get; set; }
        internal DbSet<Store> Stores { get; set; }
        internal DbSet<Menu> Menus { get; set; }
        internal DbSet<MenuCategory> MenuCategories { get; set; }
        internal DbSet<MenuItem> MenuItems { get; set; }
        internal DbSet<MenuItemDiscount> MenuItemDiscounts { get; set; }
        internal DbSet<MenuOptionGroup> MenuOptionGroups { get; set; }
        internal DbSet<MenuOption> MenuOptions { get; set; }
        internal DbSet<Order> Orders { get; set; }
        internal DbSet<ParcelOrder> ParcelOrders { get; set; }
        internal DbSet<StoreDeliveryOrder> StoreDeliveryOrders { get; set; }
        internal DbSet<RideOrder> RideOrders { get; set; }
        internal DbSet<DeliveryItem> DeliveryItems { get; set; }
        internal DbSet<Offer> Offers { get; set; }
        internal DbSet<OfferItem> OfferItems { get; set; }
        internal DbSet<OrderOffer> OrderOffers { get; set; }
        internal DbSet<OrderOfferItem> OrderOfferItems { get; set; }
        internal DbSet<Cart> Carts { get; set; }
        internal DbSet<CartItem> CartItems { get; set; }
        internal DbSet<CartItemOption> CartItemOptions { get; set; }
        internal DbSet<OrderPayment> OrderPayments { get; set; }
        internal DbSet<FileUpload> Files { get; set; }
        internal DbSet<OrderAttachment> OrderAttachments { get; set; }
        internal DbSet<Notification> Notifications { get; set; }
        internal DbSet<NotificationSetting> NotificationSettings { get; set; }
        internal DbSet<OrderFinancial> OrderFinancials { get; set; }
        internal DbSet<OrderCaptainOffer> OrderCaptainOffers { get; set; }
        internal DbSet<OrderDispatchAttempt> OrderDispatchAttempts { get; set; }
        internal DbSet<OrderAssignment> OrderAssignments { get; set; }
        internal DbSet<RideFareCounterOffer> RideFareCounterOffers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasSequence<long>("order_numbers_seq")
                   .StartsAt(1)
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
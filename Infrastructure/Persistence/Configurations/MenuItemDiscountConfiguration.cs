namespace Infrastructure.Persistence.Configurations;

public sealed class MenuItemDiscountConfiguration : IEntityTypeConfiguration<MenuItemDiscount>
{
    public void Configure(EntityTypeBuilder<MenuItemDiscount> builder)
    {
        builder.ToTable("MenuItemDiscounts", table =>
        {
            table.HasCheckConstraint(
                "CK_MenuItemDiscounts_DiscountValue",
                "\"DiscountValue\" > 0");

            table.HasCheckConstraint(
                "CK_MenuItemDiscounts_DateRange",
                "\"EndAt\" IS NULL OR \"EndAt\" > \"StartAt\"");
        });

        builder.Property(x => x.DiscountValue)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(x => x.MenuItemId);
    }
}
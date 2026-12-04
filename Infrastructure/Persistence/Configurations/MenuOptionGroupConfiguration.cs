namespace Infrastructure.Persistence.Configurations
{
    internal sealed class MenuOptionGroupConfiguration : IEntityTypeConfiguration<MenuOptionGroup>
    {
        public void Configure(EntityTypeBuilder<MenuOptionGroup> builder)
        {
            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_MenuOptionGroups_MinSelect",
                    "\"MinSelect\" >= 0");

                t.HasCheckConstraint(
                    "CK_MenuOptionGroups_MaxSelect",
                    "\"MaxSelect\" >= \"MinSelect\"");

                t.HasCheckConstraint(
                    "CK_MenuOptionGroups_Required",
                    "\"IsRequired\" = FALSE OR \"MinSelect\" >= 1");

                t.HasCheckConstraint(
                    "CK_MenuOptionGroups_SingleSelection",
                    "\"SelectionType\" <> 0 OR \"MaxSelect\" <= 1");
            });

            builder.HasOne(x => x.MenuItem)
                .WithMany(x => x.MenuOptionGroups)
                .HasForeignKey(x => x.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.MenuItemId);

            builder.HasIndex(x => new { x.MenuItemId, x.SortOrder });
        }
    }
}

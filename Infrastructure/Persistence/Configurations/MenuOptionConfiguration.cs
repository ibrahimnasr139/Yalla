namespace Infrastructure.Persistence.Configurations
{
    internal sealed class MenuOptionConfiguration : IEntityTypeConfiguration<MenuOption>
    {
        public void Configure(EntityTypeBuilder<MenuOption> builder)
        {
            builder.HasOne(x => x.MenuOptionGroup)
                   .WithMany(x => x.MenuOptions)
                   .HasForeignKey(x => x.MenuOptionGroupId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
namespace Infrastructure.Repositories
{
    internal sealed class MenuItemRepository : IMenuItemRepository
    {
        private readonly AppDbContext _context;
        public MenuItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MenuItem?> GetMenuItemAsync(Guid menuItemId, CancellationToken cancellationToken)
        {
            return await _context.MenuItems
                .Include(m => m.MenuCategory)
                    .ThenInclude(mc => mc.Menu)
                .Include(m => m.MenuOptionGroups)
                    .ThenInclude(og => og.MenuOptions)
                .FirstOrDefaultAsync(m => m.Id == menuItemId, cancellationToken);
        }
    }
}
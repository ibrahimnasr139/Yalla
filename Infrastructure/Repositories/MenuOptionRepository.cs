namespace Infrastructure.Repositories
{
    internal sealed class MenuOptionRepository : IMenuOptionRepository
    {
        private readonly AppDbContext _context;
        public MenuOptionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MenuOption?> GetMenuOptionAsync(Guid menuOptionId, CancellationToken cancellationToken)
        {
            return await _context.MenuOptions.FirstOrDefaultAsync(m => m.Id == menuOptionId && m.IsAvailable, cancellationToken);
        }
    }
}
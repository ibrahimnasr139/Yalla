namespace Infrastructure.Repositories
{
    internal sealed class CaptainRepository : ICaptainRepository
    {
        private readonly AppDbContext _context;
        public CaptainRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCaptainAsync(Captain captain, CancellationToken cancellationToken)
        {
            await _context.Captains.AddAsync(captain, cancellationToken);
        }
        public async Task<bool> ExistsByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            return await _context.Captains.AnyAsync(c => c.UserId == userId, cancellationToken);
        }
        public async Task<Captain?> GetCaptainByUserIdAsync(string userId, CancellationToken cancellationToken)
        {
            return await _context.Captains.FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        }
    }
}
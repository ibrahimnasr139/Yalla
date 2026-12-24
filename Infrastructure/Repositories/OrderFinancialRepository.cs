using Application.Features.Captains.Dtos;

namespace Infrastructure.Repositories
{
    internal sealed class OrderFinancialRepository : IOrderFinancialRepository
    {
        private readonly AppDbContext _context;
        public OrderFinancialRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<CaptainTodayStatsDto> GetCaptainTodayStatsAsync(Guid captainId, CancellationToken cancellationToken)
        {
            var stats = await _context.OrderFinancials
                .Where(of => of.CaptainId == captainId && of.CreatedAt >= DateTime.UtcNow.Date)
                .GroupBy(of => 1)
                .Select(g => new CaptainTodayStatsDto
                {
                    EarningsPiastres = g.Sum(of => of.CaptainNetAmountPiastres),
                    //GoalPiastres = g.Sum(of => of.GoalPiastres),
                    GoalPiastres = 0,
                    Trips = g.Count()
                }).FirstOrDefaultAsync(cancellationToken);
            return stats ?? new CaptainTodayStatsDto();
        }
    }
}
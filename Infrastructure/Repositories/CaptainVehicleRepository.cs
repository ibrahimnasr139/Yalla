using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class CaptainVehicleRepository : ICaptainVehicleRepository
    {
        private readonly AppDbContext _context;
        public CaptainVehicleRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCaptainVehicleAsync(CaptainVehicle captainVehicle, CancellationToken cancellationToken)
        {
            await _context.CaptainVehicles.AddAsync(captainVehicle, cancellationToken);
        }
    }
}
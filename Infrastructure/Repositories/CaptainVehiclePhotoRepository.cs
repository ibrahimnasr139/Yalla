namespace Infrastructure.Repositories
{
    internal sealed class CaptainVehiclePhotoRepository : ICaptainVehiclePhotoRepository
    {
        private readonly AppDbContext _context;
        public CaptainVehiclePhotoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCaptainVehiclePhotosAsync(IEnumerable<CaptainVehiclePhoto> captainVehiclePhotos, CancellationToken cancellationToken)
        {
            await _context.CaptainVehiclePhotos.AddRangeAsync(captainVehiclePhotos, cancellationToken);
        }
    }
}
using Domain.Enums;
using System.Xml.Linq;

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
        public async Task CreateCaptainVehiclePhotoAsync(CaptainVehiclePhoto captainVehiclePhoto, CancellationToken cancellationToken)
        {
            await _context.CaptainVehiclePhotos.AddAsync(captainVehiclePhoto, cancellationToken);
        }
        public async Task<List<CaptainVehiclePhoto>> GetCaptainVehiclePhotosByTypeAsync(Guid vehicleId, VehiclePhotoType photoType, CancellationToken cancellationToken)
        {
            var result = await _context.CaptainVehiclePhotos
                .Where(vp => vp.VehicleId == vehicleId && vp.PhotoType == photoType)
                .OrderByDescending(vp => vp.CreatedAt)
                .ToListAsync(cancellationToken);
            return result!;
        }
    }
}
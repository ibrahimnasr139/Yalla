using Application.Features.Captains.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class CaptainVehicleRepository : ICaptainVehicleRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CaptainVehicleRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task CreateCaptainVehicleAsync(CaptainVehicle captainVehicle, CancellationToken cancellationToken)
        {
            await _context.CaptainVehicles.AddAsync(captainVehicle, cancellationToken);
        }
        public async Task<CaptainVehicleDetailsDto> GetCaptainVehicleDetailsAsync(Guid captainId, CancellationToken cancellationToken)
        {
            var result = await _context.CaptainVehicles
                .Where(cv => cv.CaptainId == captainId)
                .ProjectTo<CaptainVehicleDetailsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
            return result!;
        }
        public async Task<List<CaptainVehicle>> GetAllCaptainVehiclesByVehicleTypeAsync(CancellationToken cancellationToken)
        {
            var result = await _context.CaptainVehicles
                .Where(cv => cv.VerificationStatus == VerificationStatus.VERIFIED)
                .ToListAsync(cancellationToken);
            return result!;
        }
    }
}
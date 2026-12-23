using Application.Features.Captains.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Infrastructure.Repositories
{
    internal sealed class CaptainRepository : ICaptainRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CaptainRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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
            return await _context.Captains.Include(c => c.Vehicle).FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        }
        public async Task<CaptainProfileDto> GetCaptainProfileAsync(string userId, CancellationToken cancellationToken)
        {
            var result = await _context.Captains
                 .Where(c => c.UserId == userId)
                 .ProjectTo<CaptainProfileDto>(_mapper.ConfigurationProvider)
                 .FirstOrDefaultAsync(cancellationToken);
            return result!;
        }
        public async Task<CaptainVerificationDto> GetCaptainVerificationStatusAsync(string userId, Guid captainId, CancellationToken cancellationToken)
        {
            var result = await _context.Captains
                .Where(c => c.UserId == userId && c.Id == captainId)
                .ProjectTo<CaptainVerificationDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(cancellationToken);
            return result!;
        }
    }
}
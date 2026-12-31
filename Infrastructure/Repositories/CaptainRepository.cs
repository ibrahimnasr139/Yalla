using Application.Features.Captains.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Enums;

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
        public async Task<IReadOnlyCollection<Guid>> GetEligibleCaptainIdsAsync(IReadOnlyCollection<Guid> captainIds, CancellationToken cancellationToken)
        {
            if (captainIds.Count == 0)
                return [];

            return await GetEligibleCaptainsQuery(captainIds)
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyCollection<Guid>> GetEligibleRideCaptainIdsAsync(IReadOnlyCollection<Guid> captainIds,
            VehicleType vehicleType, VehicleCategory? vehicleCategory, Gender? passengerGender, CancellationToken cancellationToken)
        {
            if (captainIds.Count == 0)
                return [];

            var query = GetEligibleCaptainsQuery(captainIds)
                .Where(c => c.Vehicle.Type == vehicleType);

            if (vehicleType == VehicleType.CAR)
                query = query.Where(c => c.Vehicle.VehicleCategory == vehicleCategory);

            if (passengerGender == Gender.FEMALE && vehicleType != VehicleType.CAR)
                query = query.Where(c => c.User.Gender == Gender.FEMALE);

            return await query.Select(c => c.Id).ToListAsync(cancellationToken);
        }
        private IQueryable<Captain> GetEligibleCaptainsQuery(IReadOnlyCollection<Guid> captainIds)
        {
            return _context.Captains
                .Where(c => captainIds.Contains(c.Id))
                .Where(c => c.User.IsActive && c.IsVerified &&
                    c.AvailabilityStatus == AvailabilityStatus.ONLINE &&
                    c.Vehicle.VerificationStatus == VerificationStatus.VERIFIED &&
                    !c.OrderCaptainOffers.Any(o => o.Status == CaptainOfferStatus.WAITING
                    || o.Status == CaptainOfferStatus.ACCEPTED));
        }
        public async Task<List<Captain>> GetAvailableCaptainsForRideQuoteAsync(CancellationToken cancellationToken)
        {
            return await _context.Captains
                .Include(c => c.Vehicle)
                .Include(c => c.User)
                .Where(c => c.User.IsActive && c.IsVerified && c.AvailabilityStatus == AvailabilityStatus.ONLINE &&
                    c.Vehicle.VerificationStatus == VerificationStatus.VERIFIED &&
                    !c.OrderAssignments.Any(assignment => assignment.Status == OrderAssignmentStatus.ASSIGNED ||
                        assignment.Status == OrderAssignmentStatus.ARRIVED || assignment.Status == OrderAssignmentStatus.IN_PROGRESS) &&
                    !c.OrderCaptainOffers.Any(offer => offer.Status == CaptainOfferStatus.WAITING || offer.Status == CaptainOfferStatus.ACCEPTED))
                .ToListAsync(cancellationToken);
        }
    }
}
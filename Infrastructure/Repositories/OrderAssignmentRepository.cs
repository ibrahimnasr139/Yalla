using Domain.Enums;

namespace Infrastructure.Repositories
{
    internal sealed class OrderAssignmentRepository : IOrderAssignmentRepository
    {
        private readonly AppDbContext _context;
        public OrderAssignmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> CaptainHasActiveAssignmentAsync(Guid captainId, CancellationToken cancellationToken)
        {
            return await _context.OrderAssignments
                   .AnyAsync(x => x.CaptainId == captainId && (x.Status == OrderAssignmentStatus.ASSIGNED ||
                        x.Status == OrderAssignmentStatus.ARRIVED || x.Status == OrderAssignmentStatus.IN_PROGRESS), cancellationToken);
        }
        public async Task CreateOrderAssignmentAsync(OrderAssignment orderAssignment, CancellationToken cancellationToken)
        {
            await _context.OrderAssignments.AddAsync(orderAssignment, cancellationToken);
        }
    }
}
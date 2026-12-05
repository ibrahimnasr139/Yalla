namespace Infrastructure.Repositories
{
    internal sealed class OrderAttachmentRepository : IOrderAttachmentRepository
    {
        private readonly AppDbContext _context;
        public OrderAttachmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderAttachmentsAsync(IEnumerable<OrderAttachment> orderAttachments, CancellationToken cancellationToken)
        {
            await _context.OrderAttachments.AddRangeAsync(orderAttachments, cancellationToken);
        }
    }
}
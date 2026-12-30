namespace Infrastructure.Repositories
{
    internal sealed class OrderPaymentRepository : IOrderPaymentRepository
    {
        private readonly AppDbContext _context;
        public OrderPaymentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderPaymentsAsync(IEnumerable<OrderPayment> orderPayments, CancellationToken cancellationToken)
        {
            await _context.OrderPayments.AddRangeAsync(orderPayments, cancellationToken);
        }
        public async Task CreateOrderPaymentAsync(OrderPayment orderPayment, CancellationToken cancellationToken)
        {
            await _context.OrderPayments.AddAsync(orderPayment, cancellationToken);
        }
    }
}
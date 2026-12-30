namespace Application.Contracts.Repositories
{
    public interface IOrderPaymentRepository
    {
        Task CreateOrderPaymentsAsync(IEnumerable<OrderPayment> orderPayments, CancellationToken cancellationToken);
        Task CreateOrderPaymentAsync(OrderPayment orderPayment, CancellationToken cancellationToken);
    }
}
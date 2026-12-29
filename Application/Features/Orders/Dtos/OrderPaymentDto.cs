namespace Application.Features.Orders.Dtos
{
    public sealed class OrderPaymentDto
    {
        public Purpose Purpose { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; }
        public int AmountPiastres { get; set; }
    }
}
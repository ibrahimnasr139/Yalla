namespace Application.Features.Orders.Dtos
{
    public sealed class PaymentDto
    {
        public PaymentMethod Method { get; set; }
        public Purpose Purpose { get; set; }
    }
}
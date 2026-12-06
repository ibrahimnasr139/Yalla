namespace Application.Features.Orders.Dtos
{
    public sealed class PaymentDto
    {
        public Purpose Purpose { get; set; }
        public PaymentMethod Method { get; set; }
    }
}
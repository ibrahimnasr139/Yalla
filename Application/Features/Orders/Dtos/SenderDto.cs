namespace Application.Features.Orders.Dtos
{
    public sealed record SenderDto
    {
        public string Name { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}
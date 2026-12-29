namespace Application.Features.Orders.Dtos
{
    public sealed class FareDto
    {
        public List<LineDto> Lines { get; set; } = [];
        public int TotalPiastres { get; set; }
    }
    public sealed class LineDto
    {
        public string Label { get; set; } = default!;
        public int AmountPiastres { get; set; }
        public string Kind { get; set; } = default!;
    }
}
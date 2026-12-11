namespace Application.Features.Auth.Dtos
{
    public sealed class VehicleDto
    {
        public VehicleType Type { get; set; }
        public string Make { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public string Color { get; set; } = default!;
        public string PlateNumber { get; set; } = default!;
    }
}
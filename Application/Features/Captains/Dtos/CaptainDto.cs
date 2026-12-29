namespace Application.Features.Captains.Dtos
{
    public sealed class CaptainDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Vehicle { get; set; } = default!;
        public string Plate { get; set; } = default!;
    }
}
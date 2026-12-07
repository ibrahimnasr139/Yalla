namespace Application.Features.Restaurant.Dtos
{
    public sealed class OptionGroupDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public SelectionType SelectionType { get; set; }
        public bool IsRequired { get; set; }
        public int MinSelect { get; set; }
        public int MaxSelect { get; set; }
        public List<OptionItemDto> Options { get; set; } = new();
    }
}
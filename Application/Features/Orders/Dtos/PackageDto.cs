namespace Application.Features.Orders.Dtos
{
    public sealed class PackageDto
    {
        public PackageType Type { get; set; }
        public PackageSize Size { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool IsFragile { get; set; }
        public int DeclaredValuePiastres { get; set; }
    }
}
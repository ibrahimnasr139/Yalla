namespace Application.Features.Auth.Dtos
{
    public sealed class DocumentFileDto
    {
        public SideType Side { get; set; }
        public Guid FileUploadId { get; set; }
    }
}
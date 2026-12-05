namespace Application.Contracts.Repositories
{
    public interface IOrderAttachmentRepository
    {
        Task CreateOrderAttachmentsAsync(IEnumerable<OrderAttachment> orderAttachments, CancellationToken cancellationToken);
    }
}
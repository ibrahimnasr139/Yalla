namespace Application.Contracts.Repositories
{
    public interface ICaptainDocumentRepository
    {
        Task CreateCaptainDocumentsAsync(IEnumerable<CaptainDocument> captainDocuments, CancellationToken cancellationToken);
        Task CreateCaptainDocumentAsync(CaptainDocument captainDocument, CancellationToken cancellationToken);
        Task<List<CaptainDocument>> GetCaptainDocumentsByTypeAsync(Guid captainId, CaptainDocumentType documentType, CancellationToken cancellationToken);
    }
}
namespace Application.Contracts.Repositories
{
    public interface ICaptainDocumentRepository
    {
        Task CreateCaptainDocumentsAsync(IEnumerable<CaptainDocument> captainDocuments, CancellationToken cancellationToken);
    }
}
namespace Infrastructure.Repositories
{
    internal sealed class CaptainDocumentRepository : ICaptainDocumentRepository
    {
        private readonly AppDbContext _context;
        public CaptainDocumentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateCaptainDocumentsAsync(IEnumerable<CaptainDocument> captainDocuments, CancellationToken cancellationToken)
        {
            await _context.CaptainDocuments.AddRangeAsync(captainDocuments, cancellationToken);
        }
    }   
}
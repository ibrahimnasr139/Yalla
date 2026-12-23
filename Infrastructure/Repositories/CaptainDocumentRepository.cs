using Domain.Enums;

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
        public async Task CreateCaptainDocumentAsync(CaptainDocument captainDocument, CancellationToken cancellationToken)
        {
            await _context.CaptainDocuments.AddAsync(captainDocument, cancellationToken);
        }
        public async Task<List<CaptainDocument>> GetCaptainDocumentsByTypeAsync(Guid captainId, CaptainDocumentType documentType, CancellationToken cancellationToken)
        {
            return await _context.CaptainDocuments
                .Where(d => d.CaptainId == captainId && d.DocumentType == documentType)
                .OrderByDescending(d => d.SubmittedAt)
                .ToListAsync(cancellationToken);
        }
    }
}
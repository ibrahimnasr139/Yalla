namespace Infrastructure.Repositories
{
    internal sealed class FileUploadRepository : IFileUploadRepository
    {
        private readonly AppDbContext _context;
        public FileUploadRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<FileUpload>> GetFilesByIdsAsync(List<Guid> fileIds, string userId, CancellationToken cancellationToken)
        {
            return await _context.Files.Where(f => fileIds.Contains(f.Id) && f.UploadedBy == userId)
                .ToListAsync(cancellationToken);
        }
    }
}
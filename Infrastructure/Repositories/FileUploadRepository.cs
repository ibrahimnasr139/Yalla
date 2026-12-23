namespace Infrastructure.Repositories
{
    internal sealed class FileUploadRepository : IFileUploadRepository
    {
        private readonly AppDbContext _context;
        public FileUploadRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateFileAsync(FileUpload fileUpload, CancellationToken cancellationToken)
        {
            await _context.Files.AddAsync(fileUpload, cancellationToken);
        }
        public async Task<List<FileUpload>> GetFilesByIdsAsync(List<Guid> fileIds, string userId, CancellationToken cancellationToken)
        {
            return await _context.Files.AsNoTracking().Where(f => fileIds.Contains(f.Id) && f.UploadedBy == userId)
                .ToListAsync(cancellationToken);
        }
        public async Task<FileUpload?> GetFileByIdAsync(Guid fileId, string userId, CancellationToken cancellationToken)
        {
            return await _context.Files.FirstOrDefaultAsync(f => f.Id == fileId && f.UploadedBy == userId, cancellationToken);
        }
    }
}
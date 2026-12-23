namespace Application.Contracts.Repositories
{
    public interface IFileUploadRepository
    {
        Task CreateFileAsync(FileUpload fileUpload, CancellationToken cancellationToken);
        Task<List<FileUpload>> GetFilesByIdsAsync(List<Guid> fileIds, string userId, CancellationToken cancellationToken);
        Task<FileUpload?> GetFileByIdAsync(Guid fileId, string userId, CancellationToken cancellationToken);
    }
}
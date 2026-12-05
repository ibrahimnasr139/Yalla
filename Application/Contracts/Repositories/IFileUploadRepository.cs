namespace Application.Contracts.Repositories
{
    public interface IFileUploadRepository
    {
        Task<List<FileUpload>> GetFilesByIdsAsync(List<Guid> fileIds, string userId, CancellationToken cancellationToken);
    }
}
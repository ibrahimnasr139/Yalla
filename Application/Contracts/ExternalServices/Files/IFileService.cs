using Application.Contracts.ExternalServices.Files.Dtos;
using Microsoft.AspNetCore.Http;

namespace Application.Contracts.ExternalServices.Files
{
    public interface IFileService
    {
        long GetMaxSize(FileType fileType);
        string GetPath(string fileId, string name, string? folder, string originalFileName);
        FileType GetFileType(string contentType);
        string CreateCdnUrl(string path);
        string CreateUploadUrl(string path);
        Task<string?> UploadFileAsync(IFormFile file, string path);
        Task<CreateUploadDto?> CreateUploadCredentialsAsync(string title, long Size, CancellationToken cancellationToken);
        Task<string> GenerateVideoPlaybackUrlAsync(string videoId, CancellationToken cancellationToken);
    }
}
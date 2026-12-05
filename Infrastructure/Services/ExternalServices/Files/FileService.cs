using Application.Constants;
using Application.Contracts.ExternalServices.Files;
using Application.Contracts.ExternalServices.Files.Dtos;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Web;

namespace Infrastructure.Services.ExternalServices.Files
{
    internal sealed class FileService : IFileService
    {
        private readonly Application.Common.Options.FileOptions _fileOptions;
        private readonly IOptions<BunnyOptions> _bunnyOptions;
        private readonly HttpClient _httpClient;
        public FileService(IOptions<Application.Common.Options.FileOptions> fileOptions, IOptions<BunnyOptions> bunnyOptions,
            HttpClient httpClient)
        {
            _fileOptions = fileOptions.Value;
            _bunnyOptions = bunnyOptions;
            _httpClient = httpClient;
        }
        public long GetMaxSize(FileType fileType) => fileType switch
        {
            FileType.IMAGE => _fileOptions.ImageMaxSize,
            FileType.DOCUMENT => _fileOptions.DocumentMaxSize,
            _ => 0,
        };
        public string GetPath(string fileId, string name, string? folder, string originalFileName)
        {
            var sanitizedFolder = string.IsNullOrWhiteSpace(folder) ? string.Empty : folder.Trim('/');
            var sanitizedFileName = name.Replace(" ", "_");
            var extension = Path.GetExtension(originalFileName);

            return string.IsNullOrEmpty(sanitizedFolder)
                ? $"{fileId}_{sanitizedFileName}{extension}"
                : $"{sanitizedFolder}/{fileId}_{sanitizedFileName}{extension}";
        }
        public FileType GetFileType(string contentType) => contentType switch
        {
            var ct when ct.StartsWith(FileConstants.Image) => FileType.IMAGE,
            var ct when ct.StartsWith(FileConstants.Video) => FileType.VIDEO,
            _ => FileType.DOCUMENT
        };
        public string CreateCdnUrl(string path)
        {
            var encodedPath = HttpUtility.UrlPathEncode(path);
            return $"{_bunnyOptions.Value.CdnUrl.TrimEnd('/')}/{encodedPath.TrimStart('/')}";
        }
        public string CreateUploadUrl(string path)
        {
            var encodedPath = HttpUtility.UrlPathEncode(path);
            return $"https://{_bunnyOptions.Value.HostName}/{_bunnyOptions.Value.StorageZoneName}/{encodedPath.TrimStart('/')}";
        }
        public async Task<string?> UploadFileAsync(IFormFile file, string path)
        {
            var uploadUrl = CreateUploadUrl(path);

            using var stream = file.OpenReadStream();
            using var content = new StreamContent(stream);
            content.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            using var request = new HttpRequestMessage(HttpMethod.Put, uploadUrl) { Content = content };
            request.Headers.Add(FileConstants.AccessKey, _bunnyOptions.Value.AccessKey);

            var response = await _httpClient.SendAsync(request);

            return response.IsSuccessStatusCode ? CreateCdnUrl(path) : null;
        }
        public async Task<CreateUploadDto?> CreateUploadCredentialsAsync(string title, long Size, CancellationToken cancellationToken)
        {
            var libraryId = _bunnyOptions.Value.VideoLibraryId;
            var apiKey = _bunnyOptions.Value.StreamKey;

            var video = await CreateVideoObjectAsync(title, libraryId, apiKey, cancellationToken);
            if (video is null)
                return null;

            var expirationTime = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
            var signature = GenerateSignature(libraryId, apiKey, expirationTime, video.Guid);

            return new CreateUploadDto
            {
                VideoId = video.Guid,
                LibraryId = libraryId,
                ExpirationTime = expirationTime,
                Signature = signature,
                HlsUrl = $"{_bunnyOptions.Value.VideoCdnUrl.TrimEnd('/')}/{video.Guid}/playlist.m3u8"
            };
        }
        private async Task<BunnyVideoResponseDto?> CreateVideoObjectAsync(string title, string libraryId, string apiKey, CancellationToken cancellationToken)
        {
            var url = $"{FileConstants.BunnyStreamBaseUrl}/{libraryId}/{FileConstants.Videos}";

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(new { title })
            };
            request.Headers.Add(FileConstants.AccessKey, apiKey);

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<BunnyVideoResponseDto>(json);
        }
        private static string GenerateSignature(string libraryId, string apiKey, long expirationTime, string videoId)
        {
            var signatureString = $"{libraryId}{apiKey}{expirationTime}{videoId}";
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(signatureString));
            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }
        public async Task<string> GenerateVideoPlaybackUrlAsync(string videoId, CancellationToken cancellationToken)
        {
            var options = _bunnyOptions.Value;
            var videoPath = $"/{videoId}/playlist.m3u8";
            return $"{options.VideoCdnUrl.TrimEnd('/')}/" + videoPath;
        }
    }
}
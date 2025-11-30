using Microsoft.AspNetCore.Http;

namespace StrategicStudiesPlatform.Domain.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folderName, long maxSizeInMB = 10);
        Task<string> UploadFileAsync(byte[] fileBytes, string fileName, string folderName);
        bool DeleteFile(string filePath);

        bool IsPdf(IFormFile file);
    }
}

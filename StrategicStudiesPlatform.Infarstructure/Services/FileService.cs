
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using StrategicStudiesPlatform.Domain.Interfaces;

namespace StrategicStudiesPlatform.Infarstructure.Services
{

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _wwwroot;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
            _wwwroot = !string.IsNullOrEmpty(_env?.WebRootPath) ? _env.WebRootPath : Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        private string GetUploadPath(string folderName)
        {
            var uploadPath = Path.Combine(_wwwroot, "uploads", folderName);
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);
            return uploadPath;
        }

        public bool IsPdf(IFormFile file)
        {
            return file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
                   || file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folderName, long maxSizeInMB = 30)
        {
            if (file == null || file.Length == 0) throw new ArgumentException("الملف غير موجود.");
            long maxBytes = maxSizeInMB * 1024 * 1024 * 30; // CORRECT
            if (file.Length > maxBytes) throw new ArgumentException($"الملف أكبر من {maxSizeInMB} MB");
            if (!IsPdf(file)) throw new ArgumentException("يجب رفع ملف PDF فقط.");

            string uploadPath = GetUploadPath(folderName);
            string uniqueName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadPath, uniqueName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            // return a web-friendly relative path (starts with '/')
            return $"/uploads/{folderName}/{uniqueName}";
        }

        public async Task<string> UploadFileAsync(byte[] fileBytes, string fileName, string folderName)
        {
            if (fileBytes == null || fileBytes.Length == 0) throw new ArgumentException("الملف غير صالح.");

            string uploadPath = GetUploadPath(folderName);
            string uniqueName = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
            string filePath = Path.Combine(uploadPath, uniqueName);

            await File.WriteAllBytesAsync(filePath, fileBytes);
            return $"/uploads/{folderName}/{uniqueName}";
        }

        public bool DeleteFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return false;

            // Normalize: remove leading '/'
            var relative = filePath.TrimStart('/', '\\');
            var fullPath = Path.Combine(_wwwroot, relative);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
            return false;
        }
    
}
}

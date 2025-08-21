using MiniML.API.Models;

namespace MiniML.API.Services;

public interface ICsvProcessingService
{
    Task<UploadResponse> ProcessCsvFileAsync(IFormFile file);
    string FormatFileSize(long bytes);
}

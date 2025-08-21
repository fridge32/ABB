namespace MiniML.API.Models;

public class FileMetadata
{
    public string Name { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public int Records { get; set; }
    public int Columns { get; set; }
    public string PassRate { get; set; } = string.Empty;
    public string DateRange { get; set; } = string.Empty;
    public string? DownloadUrl { get; set; }
}

public class UploadResponse
{
    public bool Success { get; set; }
    public FileMetadata? Metadata { get; set; }
    public string? Message { get; set; }
    public string? Error { get; set; }
}

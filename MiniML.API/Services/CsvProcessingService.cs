using CsvHelper;
using CsvHelper.Configuration;
using MiniML.API.Models;
using System.Globalization;
using System.Text;

namespace MiniML.API.Services;

public class CsvProcessingService : ICsvProcessingService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<CsvProcessingService> _logger;

    public CsvProcessingService(IWebHostEnvironment environment, ILogger<CsvProcessingService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<UploadResponse> ProcessCsvFileAsync(IFormFile file)
    {
        try
        {
            // Validate file
            if (file == null || file.Length == 0)
            {
                return new UploadResponse
                {
                    Success = false,
                    Error = "No file uploaded"
                };
            }



            // Validate file type
            if (!IsValidCsvFile(file))
            {
                return new UploadResponse
                {
                    Success = false,
                    Error = "Please upload a valid CSV file"
                };
            }

            // Read and parse CSV
            var csvData = await ParseCsvFileAsync(file);
            if (!csvData.Success)
            {
                return csvData;
            }



            // Save processed data for later use
            await SaveProcessedDataAsync(file.FileName, csvData.Metadata);

            return csvData;

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing CSV file: {FileName}", file?.FileName);
            return new UploadResponse
            {
                Success = false,
                Error = "Failed to process CSV file. Please ensure it is a valid CSV format."
            };
        }
    }

    private bool IsValidCsvFile(IFormFile file)
    {
        var validTypes = new[] { "text/csv", "application/csv", "text/comma-separated-values" };
        var validExtensions = new[] { ".csv" };

        // Check MIME type
        if (validTypes.Contains(file.ContentType.ToLower()))
        {
            return true;
        }

        // Check file extension
        var fileName = file.FileName.ToLower();
        return validExtensions.Any(ext => fileName.EndsWith(ext));
    }

    private async Task<UploadResponse> ParseCsvFileAsync(IFormFile file)
    {
        try
        {
            using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null,
                Delimiter = ",",
                HasHeaderRecord = true
            });

            // Read headers
            await csv.ReadAsync();
            csv.ReadHeader();
            var headers = csv.HeaderRecord?.ToList() ?? new List<string>();

            if (headers.Count == 0)
            {
                return new UploadResponse
                {
                    Success = false,
                    Error = "CSV file must contain headers"
                };
            }

            // Check if Response column exists
            var responseColumnIndex = headers.FindIndex(h => 
                h.Equals("Response", StringComparison.OrdinalIgnoreCase) ||
                h.Equals("Target", StringComparison.OrdinalIgnoreCase) ||
                h.Equals("Label", StringComparison.OrdinalIgnoreCase));

            if (responseColumnIndex == -1)
            {
                return new UploadResponse
                {
                    Success = false,
                    Error = "CSV must contain a 'Response' column for quality control analysis"
                };
            }

            // Check for timestamp column
            var hasTimestampColumn = headers.Any(h => 
                h.Contains("timestamp", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("date", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("time", StringComparison.OrdinalIgnoreCase));

            // Stream processing to reduce memory usage
            var totalRecords = 0;
            var passCount = 0;
            var dates = new List<DateTime>();
            var minDate = DateTime.MaxValue;
            var maxDate = DateTime.MinValue;

            // Process records in streaming fashion
            while (await csv.ReadAsync())
            {
                totalRecords++;

                // Count pass rate (only read the response column)
                var responseValue = csv.GetField(responseColumnIndex);
                if (int.TryParse(responseValue, out int response) && response == 1)
                {
                    passCount++;
                }

                // Collect dates if timestamp column exists (only if we haven't found enough samples)
                if (hasTimestampColumn && dates.Count < 1000) // Limit to 1000 samples for memory efficiency
                {
                    var timestampColumn = headers.FirstOrDefault(h => 
                        h.Contains("timestamp", StringComparison.OrdinalIgnoreCase) ||
                        h.Contains("date", StringComparison.OrdinalIgnoreCase) ||
                        h.Contains("time", StringComparison.OrdinalIgnoreCase));

                    if (timestampColumn != null)
                    {
                        var timestampIndex = headers.IndexOf(timestampColumn);
                        var timestampValue = csv.GetField(timestampIndex);
                        if (DateTime.TryParse(timestampValue, out DateTime date))
                        {
                            dates.Add(date);
                            if (date < minDate) minDate = date;
                            if (date > maxDate) maxDate = date;
                        }
                    }
                }

                // Log progress for large files
                if (totalRecords % 100000 == 0)
                {
                    _logger.LogInformation("Processed {RecordCount} records from {FileName}", totalRecords, file.FileName);
                }
            }

            // Calculate metadata
            var totalColumns = hasTimestampColumn ? headers.Count : headers.Count + 1; // +1 for synthetic timestamp
            var passRate = totalRecords > 0 ? Math.Round((double)passCount / totalRecords * 100, 0) : 0;

            // Calculate date range
            var dateRange = CalculateDateRange(hasTimestampColumn, dates, totalRecords, minDate, maxDate);

            return new UploadResponse
            {
                Success = true,
                Metadata = new FileMetadata
                {
                    Name = file.FileName,
                    Size = FormatFileSize(file.Length),
                    Records = totalRecords,
                    Columns = totalColumns,
                    PassRate = $"{passRate}%",
                    DateRange = dateRange,
                    DownloadUrl = $"/api/download-original/{Uri.EscapeDataString(file.FileName)}"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing CSV file");
            return new UploadResponse
            {
                Success = false,
                Error = "Failed to parse CSV file. Please ensure it is a valid CSV format."
            };
        }
    }

    private string CalculateDateRange(bool hasTimestampColumn, List<DateTime> dates, int totalRecords, DateTime minDate, DateTime maxDate)
    {
        if (hasTimestampColumn && dates.Any())
        {
            var startDate = minDate.ToString("yyyy-MM-dd");
            var endDate = maxDate.ToString("yyyy-MM-dd");
            return $"{startDate} to {endDate}";
        }
        else
        {
            // Use synthetic timestamp range
            var startDate = new DateTime(2021, 1, 1);
            var endDate = startDate.AddSeconds(totalRecords - 1);
            return $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}";
        }
    }

    private List<Dictionary<string, string>> GenerateSyntheticTimestamps(List<Dictionary<string, string>> records)
    {
        var startTimestamp = new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        
        for (int i = 0; i < records.Count; i++)
        {
            var timestamp = startTimestamp.AddSeconds(i);
            records[i]["synthetic_timestamp"] = timestamp.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }

        return records;
    }

    // Note: Synthetic timestamp generation is now handled during the streaming process
    // and doesn't require loading all records into memory

    private async Task SaveProcessedDataAsync(string fileName, FileMetadata metadata)
    {
        try
        {
            var dataPath = Path.Combine(_environment.ContentRootPath, "Data");
            Directory.CreateDirectory(dataPath);

            var processedData = new
            {
                FileName = fileName,
                ProcessedAt = DateTime.UtcNow,
                Metadata = metadata
            };

            var jsonPath = Path.Combine(dataPath, $"processed_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json");
            var json = System.Text.Json.JsonSerializer.Serialize(processedData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(jsonPath, json);
            _logger.LogInformation("Processed data saved to: {Path}", jsonPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving processed data");
        }
    }

    public string FormatFileSize(long bytes)
    {
        if (bytes == 0) return "0 Bytes";
        
        var k = 1024L;
        var sizes = new[] { "Bytes", "KB", "MB", "GB" };
        var i = (int)Math.Floor(Math.Log(bytes) / Math.Log(k));
        
        return $"{bytes / Math.Pow(k, i):F1} {sizes[i]}";
    }
}

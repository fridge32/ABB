using Microsoft.AspNetCore.Mvc;
using MiniML.API.Models;
using MiniML.API.Services;

namespace MiniML.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly ICsvProcessingService _csvProcessingService;
    private readonly ILogger<UploadController> _logger;

    public UploadController(ICsvProcessingService csvProcessingService, ILogger<UploadController> logger)
    {
        _csvProcessingService = csvProcessingService;
        _logger = logger;
    }

    /// <summary>
    /// Upload and process a CSV dataset for quality control analysis
    /// </summary>
    /// <param name="file">The CSV file to upload</param>
    /// <returns>Metadata about the processed file</returns>
    [HttpPost("dataset")]
    [ProducesResponseType(typeof(UploadResponse), 200)]
    [ProducesResponseType(typeof(UploadResponse), 400)]
    [ProducesResponseType(typeof(UploadResponse), 500)]
    public async Task<IActionResult> UploadDataset(IFormFile file)
    {
        try
        {
            _logger.LogInformation("Processing CSV file: {FileName}", file?.FileName);

            var result = await _csvProcessingService.ProcessCsvFileAsync(file);

            if (result.Success)
            {
                _logger.LogInformation("Successfully processed CSV file: {FileName}", file?.FileName);
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("Failed to process CSV file: {FileName}, Error: {Error}", file?.FileName, result.Error);
                return BadRequest(result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing CSV file: {FileName}", file?.FileName);
            return StatusCode(500, new UploadResponse
            {
                Success = false,
                Error = "An unexpected error occurred while processing the file."
            });
        }
    }

    /// <summary>
    /// Download the original uploaded file (placeholder endpoint)
    /// </summary>
    /// <param name="filename">The filename to download</param>
    /// <returns>File download response</returns>
    [HttpGet("download-original/{filename}")]
    public IActionResult DownloadOriginal(string filename)
    {
        try
        {
            // In a real implementation, you would retrieve the file from storage
            // For now, we'll return a placeholder response
            _logger.LogInformation("Download request for file: {FileName}", filename);

            return Ok(new
            {
                Message = "Download functionality would be implemented here",
                Filename = filename,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling download request for file: {FileName}", filename);
            return StatusCode(500, new { Error = "Failed to process download request" });
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    /// <returns>Service status</returns>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Service = "MiniML API",
            Version = "1.0.0"
        });
    }
}

using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AdPlatformService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdPlatformsController : ControllerBase
{
    private readonly IAdService _adService;
    private readonly ILogger<AdPlatformsController> _logger;

    public AdPlatformsController(IAdService adService, ILogger<AdPlatformsController> logger)
    {
        _adService = adService;
        _logger = logger;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadAdPlatforms(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("Upload attempt with no file");
                return BadRequest("File is required.");
            }

            if (file.ContentType != "text/plain" && Path.GetExtension(file.FileName).ToLower() != ".txt")
            {
                _logger.LogWarning("Upload attempt with invalid file type: {ContentType}", file.ContentType);
                return BadRequest("Only text files are supported.");
            }

            await using var stream = file.OpenReadStream();
            await _adService.LoadFromFileAsync(stream);
            
            _logger.LogInformation("File uploaded successfully: {FileName}", file.FileName);
            return Ok("Data uploaded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            return StatusCode(500, "Internal server error. Please try again later.");
        }
    }

    [HttpGet("search")]
    public IActionResult SearchAdPlatforms([FromQuery] string location)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                _logger.LogWarning("Search attempt with empty location");
                return BadRequest("Location is required.");
            }

            var platforms = _adService.FindAdPlatforms(location);
            
            _logger.LogInformation("Search completed for location: {Location}, found {Count} platforms", 
                location, platforms.Count());
            return Ok(platforms);
        }
        catch (ServiceNotInitializedException ex)
        {
            _logger.LogWarning(ex, "Search attempt without initialized data");
            return BadRequest(ex.Message); // Возвращаем сообщение исключения
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid location parameter");
            return BadRequest(ex.Message); // Возвращаем сообщение исключения
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for platforms");
            return StatusCode(500, "Internal server error. Please try again later.");
        }
    }
}
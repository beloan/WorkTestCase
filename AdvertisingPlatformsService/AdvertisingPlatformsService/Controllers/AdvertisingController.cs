using AdvertisingPlatformsService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdvertisingPlatformsService.Controllers
{
    [ApiController]
    [Route("api/advertising")]
    public class AdvertisingController : ControllerBase
    {
        private readonly IAdvertisingService _advertisingService;
        private readonly ILogger<AdvertisingController> _logger;

        public AdvertisingController(IAdvertisingService advertisingService, ILogger<AdvertisingController> logger)
        {
            _advertisingService = advertisingService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public IActionResult UploadFile(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file provided");
                }

                if (Path.GetExtension(file.FileName).ToLower() != ".txt")
                {
                    return BadRequest("Only .txt files are supported");
                }

                _advertisingService.LoadDataFromFile(file);

                _logger.LogInformation("File uploaded successfully");
                return Ok("Data loaded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("platforms")]
        public IActionResult GetPlatformsForLocation([FromQuery] string location)
        {
            try
            {
                if (string.IsNullOrEmpty(location))
                {
                    return BadRequest("Location parameter is required");
                }

                // Нормализуем путь
                if (!location.StartsWith("/"))
                {
                    location = "/" + location;
                }

                var platforms = _advertisingService.FindPlatformsForLocation(location);

                return Ok(new
                {
                    Location = location,
                    Platforms = platforms,
                    Count = platforms.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting platforms for location: {Location}", location);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}

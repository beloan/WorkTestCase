using Microsoft.AspNetCore.Http;

namespace AdvertisingPlatformsService.Services
{
    public interface IAdvertisingService
    {
        void LoadDataFromFile(IFormFile file);
        List<string> FindPlatformsForLocation(string location);
    }
}
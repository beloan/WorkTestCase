
namespace AdvertisingPlatformsService.Models
{
    public class AdvertisingPlatform
    {
        public string Name { get; set; }
        public List<string> Locations { get; set; }
    }

    public class LocationNode
    {
        public string Path { get; set; }
        public HashSet<string> PlatformNames { get; set; } = new();
        public Dictionary<string, LocationNode> Children { get; set; } = new();
    }
}

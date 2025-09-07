using AdvertisingPlatformsService.Models;
using Microsoft.AspNetCore.Http;

namespace AdvertisingPlatformsService.Services
{
    public class AdvertisingService : IAdvertisingService
    {
        private readonly object _lockObject = new();
        private LocationNode _root = new() { Path = "" };

        public void LoadDataFromFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            lock (_lockObject)
            {
                _root = new LocationNode { Path = "" };

                using var reader = new StreamReader(file.OpenReadStream());
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    ProcessLine(line);
                }
            }
        }

        private void ProcessLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return;

            var parts = line.Split(':', 2);
            if (parts.Length != 2)
                return;

            var platformName = parts[0].Trim();
            var locations = parts[1].Split(',')
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrEmpty(l))
                .ToList();

            foreach (var location in locations)
            {
                AddPlatformToLocation(location, platformName);
            }
        }

        private void AddPlatformToLocation(string locationPath, string platformName)
        {
            var segments = locationPath.Split('/')
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            var currentNode = _root;

            // Добавляем платформу во все родительские узлы
            var currentPath = "";
            foreach (var segment in segments)
            {
                currentPath += $"/{segment}";

                if (!currentNode.Children.ContainsKey(segment))
                {
                    currentNode.Children[segment] = new LocationNode { Path = currentPath };
                }

                currentNode = currentNode.Children[segment];
                currentNode.PlatformNames.Add(platformName);
            }
        }

        public List<string> FindPlatformsForLocation(string location)
        {
            if (string.IsNullOrEmpty(location) || location == "/")
                return GetPlatformsFromNode(_root);

            var segments = location.Split('/')
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            var currentNode = _root;
            var result = new HashSet<string>(GetPlatformsFromNode(_root));

            foreach (var segment in segments)
            {
                if (currentNode.Children.TryGetValue(segment, out var childNode))
                {
                    currentNode = childNode;
                    foreach (var platform in GetPlatformsFromNode(currentNode))
                    {
                        result.Add(platform);
                    }
                }
                else
                {
                    break;
                }
            }

            return result.ToList();
        }

        private List<string> GetPlatformsFromNode(LocationNode node)
        {
            return node.PlatformNames.ToList();
        }
    }
}

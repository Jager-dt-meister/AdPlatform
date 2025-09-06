using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Models;
using System.Text;

namespace AdPlatformService.Core.Services;

public class FileParser : IFileParser
{
    public async Task<List<AdPlatform>> ParseAsync(Stream fileStream)
    {
        if (fileStream == null)
            throw new ArgumentNullException(nameof(fileStream));
            
        var adPlatforms = new List<AdPlatform>();
        
        using var reader = new StreamReader(fileStream, Encoding.UTF8);
        string? line;
        
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var parts = line.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) continue;
            
            var name = parts[0].Trim();
            var locations = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrEmpty(l))
                .ToList();
                
            if (!string.IsNullOrEmpty(name) && locations.Count > 0)
            {
                adPlatforms.Add(new AdPlatform(name, locations));
            }
        }
        
        return adPlatforms;
    }
}
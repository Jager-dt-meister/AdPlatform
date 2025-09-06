using AdPlatformService.Core.Models;

namespace AdPlatformService.Core.Interfaces.Repositories;

public interface IAdRepository
{
    void Clear();
    void AddRange(IEnumerable<AdPlatform> adPlatforms);
    IEnumerable<string> FindAdPlatformNamesByLocation(string location);
    bool ContainsData();
}
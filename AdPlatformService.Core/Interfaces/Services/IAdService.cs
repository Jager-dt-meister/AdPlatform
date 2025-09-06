namespace AdPlatformService.Core.Interfaces.Services;

public interface IAdService
{
    Task LoadFromFileAsync(Stream fileStream);
    IEnumerable<string> FindAdPlatforms(string location);
    bool HasData();
}
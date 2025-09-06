using AdPlatformService.Core.Models;

namespace AdPlatformService.Core.Interfaces.Services;

public interface IFileParser
{
    Task<List<AdPlatform>> ParseAsync(Stream fileStream);
}
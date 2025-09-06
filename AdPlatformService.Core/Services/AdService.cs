using AdPlatformService.Core.Interfaces.Repositories;
using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Models;
using AdPlatformService.Core.Exceptions;

namespace AdPlatformService.Core.Services;

public class AdService : IAdService
{
    private readonly IAdRepository _adRepository;
    private readonly IFileParser _fileParser;

    public AdService(IAdRepository adRepository, IFileParser fileParser)
    {
        _adRepository = adRepository;
        _fileParser = fileParser;
    }

    public async Task LoadFromFileAsync(Stream fileStream)
    {
        if (fileStream == null)
            throw new ArgumentNullException(nameof(fileStream));
            
        var adPlatforms = await _fileParser.ParseAsync(fileStream);
        _adRepository.Clear();
        _adRepository.AddRange(adPlatforms);
    }
    public IEnumerable<string> FindAdPlatforms(string location)
    {
        if (!_adRepository.ContainsData())
            throw new ServiceNotInitializedException("Service has not been initialized with data. Please upload a file first.");

        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location cannot be null or empty.", nameof(location));

        return _adRepository.FindAdPlatformNamesByLocation(location);
    }

    public bool HasData()
    {
        return _adRepository.ContainsData();
    }
}
using AdPlatformService.Core.Interfaces.Repositories;
using AdPlatformService.Core.Models;
using System.Collections.Concurrent;

namespace AdPlatformService.Core.Repositories;

public class AdRepository : IAdRepository
{
    private readonly ConcurrentDictionary<string, HashSet<string>> _locationIndex = new();
    private readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

    public void Clear()
    {
        _lock.EnterWriteLock();
        try
        {
            _locationIndex.Clear();
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public void AddRange(IEnumerable<AdPlatform> adPlatforms)
    {
        _lock.EnterWriteLock();
        try
        {
            foreach (var platform in adPlatforms)
            {
                foreach (var location in platform.Locations)
                {
                    var normalizedLocation = NormalizeLocation(location);
                    
                    if (!_locationIndex.ContainsKey(normalizedLocation))
                    {
                        _locationIndex[normalizedLocation] = new HashSet<string>();
                    }
                    _locationIndex[normalizedLocation].Add(platform.Name);
                }
            }
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public IEnumerable<string> FindAdPlatformNamesByLocation(string location)
    {
        if (location == null)
            throw new ArgumentNullException(nameof(location));
            
        if (string.IsNullOrWhiteSpace(location))
            return Enumerable.Empty<string>();

        var normalizedLocation = NormalizeLocation(location);
        var result = new HashSet<string>();

        _lock.EnterReadLock();
        try
        {
            var currentPath = normalizedLocation;
            
            while (!string.IsNullOrEmpty(currentPath))
            {
                if (_locationIndex.TryGetValue(currentPath, out var platforms))
                {
                    foreach (var platform in platforms)
                    {
                        result.Add(platform);
                    }
                }
                
                var lastSlashIndex = currentPath.LastIndexOf('/');
                currentPath = lastSlashIndex > 0 ? currentPath.Substring(0, lastSlashIndex) : "";
            }
            
            if (_locationIndex.TryGetValue("/", out var rootPlatforms))
            {
                foreach (var platform in rootPlatforms)
                {
                    result.Add(platform);
                }
            }
        }
        finally
        {
            _lock.ExitReadLock();
        }

        return result;
    }

    public bool ContainsData()
    {
        _lock.EnterReadLock();
        try
        {
            return _locationIndex.Count > 0;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    private static string NormalizeLocation(string location)
    {
        if (string.IsNullOrEmpty(location) || location == "/")
            return "/";

        var normalized = location.Trim();
        if (!normalized.StartsWith('/'))
        {
            normalized = "/" + normalized;
        }

        if (normalized.EndsWith('/') && normalized.Length > 1)
        {
            normalized = normalized.TrimEnd('/');
        }

        return normalized;
    }
}
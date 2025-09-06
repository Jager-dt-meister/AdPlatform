namespace AdPlatformService.Core.Models;

public class AdPlatform
{
    public string Name { get; set; } = string.Empty;
    public List<string> Locations { get; set; } = new();
    
    public AdPlatform() { }
    
    public AdPlatform(string name, List<string> locations)
    {
        Name = name;
        Locations = locations;
    }
}
using AdPlatformService.Core.Repositories;
using AdPlatformService.Core.Models;
using FluentAssertions;

namespace AdPlatformService.Tests.Repositories;

public class InMemoryAdRepositoryTests
{
    private readonly AdRepository _repository;

    public InMemoryAdRepositoryTests()
    {
        _repository = new AdRepository();
    }

    [Fact]
    public void AddRange_ValidData_AddsToRepository()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" }),
            new AdPlatform("Ревдинский рабочий", new List<string> { "/ru/svrd/revda", "/ru/svrd/pervik" })
        };

        // Act
        _repository.AddRange(platforms);

        // Assert
        var result = _repository.FindAdPlatformNamesByLocation("/ru");
        result.Should().Contain("Яндекс.Директ");
        result.Should().NotContain("Ревдинский рабочий"); // Эта площадка не должна быть найдена для /ru
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_WithNestedLocations_ReturnsAllPlatforms()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" }),
            new AdPlatform("Ревдинский рабочий", new List<string> { "/ru/svrd/revda" }),
            new AdPlatform("Крутая реклама", new List<string> { "/ru/svrd" })
        };
        _repository.AddRange(platforms);

        // Act
        var result = _repository.FindAdPlatformNamesByLocation("/ru/svrd/revda");

        // Assert
        result.Should().Contain("Яндекс.Директ");
        result.Should().Contain("Ревдинский рабочий");
        result.Should().Contain("Крутая реклама");
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_RootLocation_ReturnsOnlyRootPlatforms()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" }),
            new AdPlatform("Глобальная реклама", new List<string> { "/" }),
            new AdPlatform("Локальная реклама", new List<string> { "/ru/msk" })
        };
        _repository.AddRange(platforms);

        // Act
        var result = _repository.FindAdPlatformNamesByLocation("/");

        // Assert
        result.Should().Contain("Глобальная реклама");
        result.Should().NotContain("Яндекс.Директ");
        result.Should().NotContain("Локальная реклама");
    }

    [Fact]
    public void Clear_RemovesAllData()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" })
        };
        _repository.AddRange(platforms);

        // Act
        _repository.Clear();

        // Assert
        var result = _repository.FindAdPlatformNamesByLocation("/ru");
        result.Should().BeEmpty();
    }

    [Fact]
    public void ContainsData_AfterAdd_ReturnsTrue()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" })
        };

        // Act
        _repository.AddRange(platforms);

        // Assert
        _repository.ContainsData().Should().BeTrue();
    }

    [Fact]
    public void ContainsData_AfterClear_ReturnsFalse()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" })
        };
        _repository.AddRange(platforms);

        // Act
        _repository.Clear();

        // Assert
        _repository.ContainsData().Should().BeFalse();
    }


    [Fact]
    public void FindAdPlatformNamesByLocation_EmptyRepository_ReturnsEmpty()
    {
        // Act
        var result = _repository.FindAdPlatformNamesByLocation("/ru");

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_NullLocation_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            _repository.FindAdPlatformNamesByLocation(null!));
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_EmptyLocation_ReturnsEmpty()
    {
        // Act
        var result = _repository.FindAdPlatformNamesByLocation("");

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_WhitespaceLocation_ReturnsEmpty()
    {
        // Act
        var result = _repository.FindAdPlatformNamesByLocation("   ");

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_DuplicatePlatforms_ReturnsDistinct()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Platform1", new List<string> { "/ru", "/ru/msk" }),
            new AdPlatform("Platform1", new List<string> { "/ru" }) // Дубликат
        };
        _repository.AddRange(platforms);

        // Act
        var result = _repository.FindAdPlatformNamesByLocation("/ru/msk");

        // Assert
        result.Should().ContainSingle().Which.Should().Be("Platform1");
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_LocationWithTrailingSlash_NormalizesCorrectly()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Platform1", new List<string> { "/ru" })
        };
        _repository.AddRange(platforms);

        // Act
        var result = _repository.FindAdPlatformNamesByLocation("/ru/");

        // Assert
        result.Should().ContainSingle().Which.Should().Be("Platform1");
    }

    [Fact]
    public void FindAdPlatformNamesByLocation_LocationWithoutLeadingSlash_NormalizesCorrectly()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Platform1", new List<string> { "/ru" })
        };
        _repository.AddRange(platforms);

        // Act
        var result = _repository.FindAdPlatformNamesByLocation("ru");

        // Assert
        result.Should().ContainSingle().Which.Should().Be("Platform1");
    }
}
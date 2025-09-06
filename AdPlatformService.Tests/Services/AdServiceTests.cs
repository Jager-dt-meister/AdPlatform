using AdPlatformService.Core.Services;
using AdPlatformService.Core.Interfaces.Repositories;
using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Models;
using AdPlatformService.Core.Exceptions;
using Moq;
using FluentAssertions;

namespace AdPlatformService.Tests.Services;

public class AdServiceTests
{
    private readonly Mock<IAdRepository> _mockRepository;
    private readonly Mock<IFileParser> _mockParser;
    private readonly AdService _service;

    public AdServiceTests()
    {
        _mockRepository = new Mock<IAdRepository>();
        _mockParser = new Mock<IFileParser>();
        _service = new AdService(_mockRepository.Object, _mockParser.Object);
    }

    [Fact]
    public async Task LoadFromFileAsync_ValidStream_CallsParserAndRepository()
    {
        // Arrange
        var platforms = new List<AdPlatform>
        {
            new AdPlatform("Яндекс.Директ", new List<string> { "/ru" })
        };
        _mockParser.Setup(p => p.ParseAsync(It.IsAny<Stream>()))
            .ReturnsAsync(platforms);
        var stream = new MemoryStream();

        // Act
        await _service.LoadFromFileAsync(stream);

        // Assert
        _mockParser.Verify(p => p.ParseAsync(stream), Times.Once);
        _mockRepository.Verify(r => r.Clear(), Times.Once);
        _mockRepository.Verify(r => r.AddRange(platforms), Times.Once);
    }

    [Fact]
    public void FindAdPlatforms_WithData_ReturnsPlatforms()
    {
        // Arrange
        var location = "/ru";
        var expectedPlatforms = new List<string> { "Яндекс.Директ" };
        _mockRepository.Setup(r => r.ContainsData()).Returns(true);
        _mockRepository.Setup(r => r.FindAdPlatformNamesByLocation(location))
            .Returns(expectedPlatforms);

        // Act
        var result = _service.FindAdPlatforms(location);

        // Assert
        result.Should().Equal(expectedPlatforms);
    }

    [Fact]
    public void FindAdPlatforms_NoData_ThrowsException()
    {
        // Arrange
        _mockRepository.Setup(r => r.ContainsData()).Returns(false);

        // Act & Assert
        _service.Invoking(s => s.FindAdPlatforms("/ru"))
            .Should().Throw<ServiceNotInitializedException>()
            .WithMessage("Service has not been initialized with data. Please upload a file first.");
    }

    [Fact]
    public void FindAdPlatforms_EmptyLocation_ThrowsArgumentException()
    {
        // Arrange
        _mockRepository.Setup(r => r.ContainsData()).Returns(true);

        // Act & Assert
        _service.Invoking(s => s.FindAdPlatforms(""))
            .Should().Throw<ArgumentException>()
            .WithMessage("Location cannot be null or empty.*");
    }

    [Fact]
    public void HasData_WhenRepositoryHasData_ReturnsTrue()
    {
        // Arrange
        _mockRepository.Setup(r => r.ContainsData()).Returns(true);

        // Act
        var result = _service.HasData();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HasData_WhenRepositoryHasNoData_ReturnsFalse()
    {
        // Arrange
        _mockRepository.Setup(r => r.ContainsData()).Returns(false);

        // Act
        var result = _service.HasData();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task LoadFromFileAsync_NullStream_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => 
            _service.LoadFromFileAsync(null!));
    }

    [Fact]
    public void FindAdPlatforms_RepositoryThrowsException_PropagatesException()
    {
        // Arrange
        var location = "/ru";
        _mockRepository.Setup(r => r.ContainsData()).Returns(true);
        _mockRepository.Setup(r => r.FindAdPlatformNamesByLocation(location))
            .Throws(new InvalidOperationException("Repository error"));

        // Act & Assert
        _service.Invoking(s => s.FindAdPlatforms(location))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("Repository error");
    }

    [Fact]
    public void HasData_WhenRepositoryIsEmpty_ReturnsFalse()
    {
        // Arrange
        _mockRepository.Setup(r => r.ContainsData()).Returns(false);

        // Act
        var result = _service.HasData();

        // Assert
        result.Should().BeFalse();
    }

}
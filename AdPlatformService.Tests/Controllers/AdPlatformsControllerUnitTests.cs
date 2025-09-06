using AdPlatformService.API.Controllers;
using AdPlatformService.Core.Interfaces.Services;
using AdPlatformService.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

namespace AdPlatformService.Tests.Controllers;

public class AdPlatformsControllerUnitTests
{
    private readonly Mock<IAdService> _mockAdService;
    private readonly Mock<ILogger<AdPlatformsController>> _mockLogger;
    private readonly AdPlatformsController _controller;

    public AdPlatformsControllerUnitTests()
    {
        _mockAdService = new Mock<IAdService>();
        _mockLogger = new Mock<ILogger<AdPlatformsController>>();
        _controller = new AdPlatformsController(_mockAdService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task UploadAdPlatforms_ValidFile_ReturnsOk()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(10);
        fileMock.Setup(f => f.ContentType).Returns("text/plain");
        fileMock.Setup(f => f.FileName).Returns("test.txt");

        // Act
        var result = await _controller.UploadAdPlatforms(fileMock.Object);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().Be("Data uploaded successfully.");
    }

    [Fact]
    public async Task UploadAdPlatforms_NoFile_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.UploadAdPlatforms(null!);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("File is required.");
    }

    [Fact]
    public void SearchAdPlatforms_ValidLocation_ReturnsOk()
    {
        // Arrange
        var location = "/ru/msk";
        var expectedPlatforms = new List<string> { "Яндекс.Директ", "Газета уральских москвичей" };
        _mockAdService.Setup(s => s.FindAdPlatforms(location)).Returns(expectedPlatforms);
        _mockAdService.Setup(s => s.HasData()).Returns(true);

        // Act
        var result = _controller.SearchAdPlatforms(location);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(expectedPlatforms);
    }

    [Fact]
    public void SearchAdPlatforms_NoData_ReturnsBadRequest()
    {
        // Arrange
        var location = "/ru/msk";
        _mockAdService.Setup(s => s.HasData()).Returns(false);
        _mockAdService.Setup(s => s.FindAdPlatforms(location))
            .Throws(new ServiceNotInitializedException("Service has not been initialized with data. Please upload a file first."));

        // Act
        var result = _controller.SearchAdPlatforms(location);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Service has not been initialized with data. Please upload a file first.");
    }

    [Fact]
    public void SearchAdPlatforms_EmptyLocation_ReturnsBadRequest()
    {
        // Act
        var result = _controller.SearchAdPlatforms("");

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Location is required.");
    }

    [Fact]
    public void SearchAdPlatforms_ServiceThrowsArgumentException_ReturnsBadRequest()
    {
        // Arrange
        var location = "/invalid location";
        _mockAdService.Setup(s => s.HasData()).Returns(true);
        _mockAdService.Setup(s => s.FindAdPlatforms(location))
            .Throws(new ArgumentException("Invalid location format"));

        // Act
        var result = _controller.SearchAdPlatforms(location);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Invalid location format");
    }

    [Fact]
    public void SearchAdPlatforms_ServiceThrowsOtherException_ReturnsInternalServerError()
    {
        // Arrange
        var location = "/ru";
        _mockAdService.Setup(s => s.HasData()).Returns(true);
        _mockAdService.Setup(s => s.FindAdPlatforms(location))
            .Throws(new Exception("Some error"));

        // Act
        var result = _controller.SearchAdPlatforms(location);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("Internal server error. Please try again later.");
    }

    [Fact]
    public void SearchAdPlatforms_ServiceThrowsServiceNotInitializedException_ReturnsBadRequest()
    {
        // Arrange
        var location = "/ru";
        _mockAdService.Setup(s => s.HasData()).Returns(true);
        _mockAdService.Setup(s => s.FindAdPlatforms(location))
            .Throws(new ServiceNotInitializedException("Custom not initialized message"));

        // Act
        var result = _controller.SearchAdPlatforms(location);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Custom not initialized message");
    }
}
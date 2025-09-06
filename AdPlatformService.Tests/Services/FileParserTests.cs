using AdPlatformService.Core.Services;
using FluentAssertions;
using System.Text;

namespace AdPlatformService.Tests.Services;

public class FileParserTests
{
    private readonly FileParser _parser;

    public FileParserTests()
    {
        _parser = new FileParser();
    }

    [Fact]
    public async Task ParseAsync_ValidFile_ReturnsAdPlatforms()
    {
        // Arrange
        var content = "Яндекс.Директ:/ru\nРевдинский рабочий:/ru/svrd/revda,/ru/svrd/pervik";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Яндекс.Директ");
        result[0].Locations.Should().ContainSingle().Which.Should().Be("/ru");
        result[1].Name.Should().Be("Ревдинский рабочий");
        result[1].Locations.Should().HaveCount(2);
        result[1].Locations.Should().Contain("/ru/svrd/revda");
        result[1].Locations.Should().Contain("/ru/svrd/pervik");
    }

    [Fact]
    public async Task ParseAsync_EmptyFile_ReturnsEmptyList()
    {
        // Arrange
        var content = "";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseAsync_InvalidLines_IgnoresThem()
    {
        // Arrange
        var content = "InvalidLine\nЯндекс.Директ:/ru\nAnotherInvalidLineWithoutColon";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().ContainSingle();
        result[0].Name.Should().Be("Яндекс.Директ");
        result[0].Locations.Should().ContainSingle().Which.Should().Be("/ru");
    }

    [Fact]
    public async Task ParseAsync_FileWithWhitespace_TrimsCorrectly()
    {
        // Arrange
        var content = "  Яндекс.Директ  :  /ru  \n  Ревдинский рабочий  :  /ru/svrd/revda  ,  /ru/svrd/pervik  ";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Яндекс.Директ");
        result[0].Locations.Should().ContainSingle().Which.Should().Be("/ru");
        result[1].Name.Should().Be("Ревдинский рабочий");
        result[1].Locations.Should().HaveCount(2);
        result[1].Locations.Should().Contain("/ru/svrd/revda");
        result[1].Locations.Should().Contain("/ru/svrd/pervik");
    }


    [Fact]
    public async Task ParseAsync_StreamWithOnlyWhitespace_ReturnsEmptyList()
    {
        // Arrange
        var content = "   \n   \t   \r\n   ";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseAsync_StreamWithEmptyLines_IgnoresEmptyLines()
    {
        // Arrange
        var content = "\n\nЯндекс.Директ:/ru\n\n\nРевдинский рабочий:/ru/svrd/revda\n";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Яндекс.Директ");
        result[1].Name.Should().Be("Ревдинский рабочий");
    }

    [Fact]
    public async Task ParseAsync_NullStream_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => 
            _parser.ParseAsync(null!));
    }

    [Fact]
    public async Task ParseAsync_StreamWithMalformedLine_IgnoresMalformedLine()
    {
        // Arrange
        var content = "Яндекс.Директ:/ru\nMalformedLineWithoutColon\nРевдинский рабочий:/ru/svrd/revda";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Яндекс.Директ");
        result[1].Name.Should().Be("Ревдинский рабочий");
    }

    [Fact]
    public async Task ParseAsync_StreamWithEmptyLocations_IgnoresPlatformWithNoLocations()
    {
        // Arrange
        var content = "Яндекс.Директ:/ru\nPlatformWithNoLocations:\nРевдинский рабочий:/ru/svrd/revda";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        // Act
        var result = await _parser.ParseAsync(stream);

        // Assert
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Яндекс.Директ");
        result[1].Name.Should().Be("Ревдинский рабочий");
    }
}
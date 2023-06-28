using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Controllers.Document;
using System.IO.Abstractions;

namespace OMS.WMS.Utilities.Test.Document;

public class DownloadControllerTests
{
    private readonly DownloadController _controller;
    private readonly Mock<IWebHostEnvironment> _webHostEnvironmentMock;

    public DownloadControllerTests()
    {
        // Create mock for IWebHostEnvironment
        _webHostEnvironmentMock = new Mock<IWebHostEnvironment>();

        // Set up temporary folder path
        _webHostEnvironmentMock.Setup(m => m.WebRootPath).Returns("C:\\Temp");

        // Initialize controller with the mocked dependencies
        _controller = new DownloadController();
    }

    [Fact]
    public void Get_ExistingFile_ReturnsFile()
    {
        // Arrange
        string fileId = "exampleFileId";
        string filePath = "C:\\Temp\\exampleFileId.txt";

        // Mock the existence of the file
        MockFile.Exists(filePath, true);

        // Mock the file content
        byte[] fileContent = new byte[] { 0x41, 0x42, 0x43 }; // Example content
        MockFile.ReadAllBytes(filePath, fileContent);

        // Act
        var result = _controller.Get(fileId) as FileContentResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal("text/plain", result.ContentType);
        Assert.Equal(fileContent, result.FileContents);
        Assert.Equal("exampleFileId.txt", result.FileDownloadName);
    }

    [Fact]
    public void Get_NonExistingFile_ReturnsNotFound()
    {
        // Arrange
        string fileId = "nonExistingFileId";
        string filePath = "C:\\Temp\\nonExistingFileId.txt";

        // Mock the non-existence of the file
        MockFile.Exists(filePath, false);

        // Act
        var result = _controller.Get(fileId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal("Not Found", result.Value);
    }

    public static class MockFile
    {
        private static Mock<IFileSystem> _fileSystemMock;

        static MockFile()
        {
            _fileSystemMock = new Mock<IFileSystem>();
        }

        public static void Exists(string filePath, bool exists)
        {
            _fileSystemMock.Setup(m => m.File.Exists(filePath)).Returns(exists);
        }

        public static void ReadAllBytes(string filePath, byte[] content)
        {
            _fileSystemMock.Setup(m => m.File.ReadAllBytes(filePath)).Returns(content);
        }

        public static IFileSystem GetMockInstance()
        {
            return _fileSystemMock.Object;
        }
    }
}

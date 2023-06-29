using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api;
using OMS.WMS.Utilities.Api.Controllers.Document;
using System.IO.Abstractions;

namespace OMS.WMS.Utilities.Test.Document;

public class DownloadControllerTests
{
    private readonly DownloadController _controller;
    private Mock<IFileSystem> _fileSystemMock;

    // Create a mock of the Directory class
    private Mock<IFileProvider> _directoryMock;
    private Mock<IPath> _pathMock; 

    public DownloadControllerTests()
    {
        // Mock the necessary dependencies
        _fileSystemMock = new Mock<IFileSystem>();
        _directoryMock = new Mock<IFileProvider>();
        _pathMock = new Mock<IPath>();

        //var mock = TypeMock.MockManager.Mock(typeof(Directory));

        _controller = new DownloadController(_directoryMock.Object);
    }

    [Fact]
    public void Get_Returns_File_When_FileExists()
    {
        // Arrange
        var fileId = "exampleFileId";
        var tempFolderPath = Path.GetTempPath(); // Replace with actual temp folder path

        var matchingFiles = new[] { $"{fileId}.*" };
        var filePath = $"{tempFolderPath}{matchingFiles[0]}";
        var fileContents = new byte[] { 1, 2, 3 }; // Replace with actual file contents

        // Arrange

        _pathMock.Setup(m => m.GetTempPath()).Returns(tempFolderPath);

        _directoryMock.Setup(m => m.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(matchingFiles);

        var contentType = filePath.GetContentTypeFromFilePath(); // Replace with expected content type

        // Act
        var result = _controller.Get(fileId);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<FileContentResult>(result);

        var fileResult = (FileContentResult)result;
        Assert.Equal(fileContents, fileResult.FileContents);
        Assert.Equal(contentType, fileResult.ContentType);
        Assert.Equal($"{fileId}.txt", fileResult.FileDownloadName);
    }

    [Fact]
    public void Get_NonExistingFile_ReturnsNotFound()
    {
        // Arrange
        string fileId = "nonExistingFileId";

        // Act
        var result = _controller.Get(fileId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
    }

    //public static class MockFile
    //{
    //    private static Mock<IFileSystem> _fileSystemMock;

    //    static MockFile()
    //    {
    //        _fileSystemMock = new Mock<IFileSystem>();
    //    }

    //    public static void Exists(string filePath, bool exists)
    //    {
    //        _fileSystemMock.Setup(m => m.File.Exists(filePath)).Returns(exists);
    //    }

    //    public static void ReadAllBytes(string filePath, byte[] content)
    //    {
    //        _fileSystemMock.Setup(m => m.File.ReadAllBytes(filePath)).Returns(content);
    //    }
    //    public static void GetFiles(string path, string searchPattern, string[] files)
    //    {
    //        _fileSystemMock.Setup(m => m.Path.GetTempPath()).Returns(path);
    //        _fileSystemMock.Setup(m => m.Directory.GetFiles(path, searchPattern)).Returns(files);
    //    }

    //    public static IFileSystem GetMockInstance()
    //    {
    //        return _fileSystemMock.Object;
    //    }
    //}
}
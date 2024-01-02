using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Controllers.Document;
using OMS.WMS.Utilities.Service.Contract;
using System.IO.Abstractions;

namespace OMS.WMS.Utilities.Test.Document;

public class DownloadControllerTests
{
    private readonly DownloadController _controller;

    // Create a mock of the Directory class
    private Mock<IFileProvider> _directoryMock;
    private Mock<IPath> _pathMock;
    private Mock<IMediator> _mediator;

    public DownloadControllerTests()
    {
        // Mock the necessary dependencies
        _directoryMock = new Mock<IFileProvider>();
        _pathMock = new Mock<IPath>();
        _mediator = new Mock<IMediator>();
        _controller = new DownloadController(_directoryMock.Object, _mediator.Object);
    }

    //[Fact]
    //public void Get_Returns_File_When_FileExists()
    //{
    //    // Arrange
    //    var fileId = "exampleFileId";
    //    var tempFolderPath = Path.GetTempPath(); 

    //    var matchingFiles = new[] { $"{fileId}.txt" };
    //    var filePath = $"{tempFolderPath}{matchingFiles[0]}";
    //    var fileContents = new byte[] { 1, 2, 3 }; 

    //    // Arrange

    //    _pathMock.Setup(m => m.GetTempPath()).Returns(tempFolderPath);

    //    _directoryMock.Setup(m => m.GetFiles(It.IsAny<string>(), It.IsAny<string>())).Returns(matchingFiles);

    //    var fileOperationsMock = new Mock<IFile>();
    //    fileOperationsMock.Setup(f => f.Exists(filePath)).Returns(true);

    //    var contentType = filePath.GetContentTypeFromFilePath(); 

    //    // Act
    //    var result = _controller.Get(fileId);

    //    // Assert
    //    Assert.NotNull(result);
    //    Assert.IsType<FileContentResult>(result);

    //    var fileResult = (FileContentResult)result;
    //    Assert.Equal(fileContents, fileResult.FileContents);
    //    Assert.Equal(contentType, fileResult.ContentType);
    //    Assert.Equal($"{fileId}.txt", fileResult.FileDownloadName);
    //}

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
}
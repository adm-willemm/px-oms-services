//using BuildingBlocks.Domain.Constants;
//using BuildingBlocks.Domain.Models;
//using BuildingBlocks.Domain.Models.Request;

using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Contract;
using OMS.WMS.Utilities.Api.Controllers.Document;
using OMS.WMS.Utilities.Service.Contract;
using OMS.WMS.Utilities.Service.Models.Input;

namespace OMS.WMS.Utilities.Test.Document;

public class UploadControllerTests
{
    private Mock<IDocumentManagementService> _docMock;
    private UploadController _controller;

    public UploadControllerTests()
    {
        _docMock = new Mock<IDocumentManagementService>(MockBehavior.Strict);
        _controller = new UploadController(_docMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public void Upload_ValidFile_ReturnsOkResultWithReferenceToken()
    {
        // Arrange
        var document = new BuildingBlocks.Domain.Models.Request.DocumentUploadRequest
        {
            File = CreateFormFile("test.txt", "This is a test file.")
        };

        var tempFolderPath = Path.GetTempPath();
        var filePath = Path.Combine(tempFolderPath, tempFolderPath + "test.txt");
        var referenceToken = Guid.NewGuid();

        _docMock.Setup(d => d.CreateDocumentAsync(It.IsAny<CreateDocumentInputModel>())).ReturnsAsync(
            new BuildingBlocks.Domain.Models.Response.SpResponse
            {
                Success = true,
            });

        // Act
        var result = _controller.Upload(document);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);

        var response = result as OkObjectResult;

        Assert.IsAssignableFrom<OkObjectResult>(response);
        Assert.Equal(response?.StatusCode, ApiStatusConstants.OK);
    }

    [Fact]
    public void Upload_InvalidFile_ReturnsBadRequest()
    {
        // Arrange
        var document = new DocumentUploadRequest
        {
            File = CreateFormFile("test.txt", string.Empty)
        };

        var tempFolderPath = Path.GetTempPath();

        // Act
        var result = _controller.Upload(document);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    private static IFormFile CreateFormFile(string fileName, string content)
    {
        var stream = new MemoryStream();
        var writer = new StreamWriter(stream);
        writer.Write(content);
        writer.Flush();
        stream.Position = 0;

        return new FormFile(stream, 0, stream.Length, "file", fileName);
    }
}

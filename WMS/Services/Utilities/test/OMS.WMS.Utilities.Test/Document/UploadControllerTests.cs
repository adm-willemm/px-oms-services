using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Controllers.Document;

namespace OMS.WMS.Utilities.Test.Document;

public class UploadControllerTests
{
    [Fact]
    public void Upload_ValidFile_ReturnsOkResultWithReferenceToken()
    {
        // Arrange
        var document = new DocumentUploadDto
        {
            File = CreateFormFile("test.txt", "This is a test file.")
        };

        var tempFolderPath = Path.GetTempPath();
        var filePath = Path.Combine(tempFolderPath, tempFolderPath + "test.txt");
        var referenceToken = Guid.NewGuid();

        var controller = new UploadController()
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        // Act
        var result = controller.Upload(document);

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
        var document = new DocumentUploadDto
        {
            File = CreateFormFile("test.txt", string.Empty)
        };

        var tempFolderPath = Path.GetTempPath();

        var controller = new UploadController();

        // Act
        var result = controller.Upload(document);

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

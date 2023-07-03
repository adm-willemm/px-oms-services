using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly string _tempFolderPath;

        public UploadController()
        {
            _tempFolderPath = Path.GetTempPath();
        }
        [HttpPost]
        public IActionResult Upload([FromForm] DocumentUploadDto document)
        {
            if (document.File.Length > 0)
            {
                // Generate a unique reference token
                var referenceToken = Guid.NewGuid();

                // Get the file extension from the inbound file's mime type
                var fileExtension = document.File.GetFileExtensionFromMimeType();

                // Construct the file path using the reference token and file extension
                var filePath = Path.Combine(_tempFolderPath, referenceToken + fileExtension);

                FileHelper.SaveToStream(document, filePath);

                // Return the reference token as a response
                return Ok(new { ReferenceToken = referenceToken });
            }
            else
            {
                return BadRequest();
            }
        }
    }
}

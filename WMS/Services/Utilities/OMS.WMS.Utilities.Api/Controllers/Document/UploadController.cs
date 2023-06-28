using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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

                // Save the file to the specified path
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    document.File.CopyTo(stream);
                }

                // Return the reference token as a response
                return Ok(new { ReferenceToken = referenceToken });
            }
            else
            {
                return BadRequest();
            }
        }

        //[HttpPost]
        //public IActionResult Upload([FromForm] Document document)
        //{
        //    if (document.File.Length > 0)
        //    {
        //        // Generate a unique reference token
        //        var referenceToken = Guid.NewGuid();

        //        // Get the file extension from the inbound file's mime type
        //        var fileExtension = GetFileExtensionFromMimeType(document.File.ContentType);

        //        // Construct the file path using the reference token and file extension
        //        var filePath = Path.Combine(_tempFolderPath, referenceToken + fileExtension);

        //        // Save the file to the specified path
        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            document.File.CopyTo(stream);
        //        }

        //        // Return the reference token as a response
        //        return Ok(new { ReferenceToken = referenceToken });
        //    }
        //    else
        //    {
        //        return BadRequest();
        //    }
        //}

    }
}

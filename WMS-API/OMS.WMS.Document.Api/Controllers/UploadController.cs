using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace OMS.WMS.Document.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;
        private readonly string _tempFolderPath;
        private readonly Dictionary<string, string> _contentTypeToExtensionMap = new Dictionary<string, string>
        {
            { "image/jpeg", ".jpeg" },
            { "image/jpg", ".jpg" },
            { "application/pdf", ".pdf" }
            // Add more mappings for other content types as needed
        };

        public UploadController()
        {
            _contentTypeProvider = new FileExtensionContentTypeProvider();
            _tempFolderPath = Path.GetTempPath();
        }
        [HttpPost]
        public IActionResult Upload([FromForm] Document document)
        {
            if (document.File.Length > 0)
            {
                // Generate a unique reference token
                var referenceToken = Guid.NewGuid();

                // Get the file extension from the inbound file's mime type
                var fileExtension = GetFileExtensionFromMimeType(document.File);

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
        private string GetFileExtensionFromMimeType(IFormFile file)
        {
            if (_contentTypeProvider.TryGetContentType(file.FileName, out var contentType))
            {
                if (_contentTypeToExtensionMap.TryGetValue(contentType, out var extension))
                {
                    return extension;
                }
            }

            return ".bin";
        }
        public class Document
        {
            public string Name { get; set; }
            public IFormFile File { get; set; }
        }
        
    }
}


using System.IO.Compression;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Document.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadController : ControllerBase
    {
        private readonly FileExtensionContentTypeProvider _contentTypeProvider;
        private readonly string _tempFolderPath;

        public DownloadController()
        {
            _contentTypeProvider = new FileExtensionContentTypeProvider();
            _tempFolderPath = Path.GetTempPath();
        }

        [HttpGet("{fileId}")]
        public IActionResult Get(string fileId)
        {
            //  get document record from file id
            Models.DocumentDto model = new Models.DocumentDto();

            //  pull file instance from graveyard storage directory... nb! _tempFolderPath wlil be configured storage directory!
            var localPath = Path.Combine(_tempFolderPath, fileId, Path.GetExtension(model.FileName));
            
            // Get the file's mime type
            var mimeType = GetMimeTypeFromFilePath(localPath);

            //// Return the file as a response
            //return File(System.IO.File.ReadAllBytes(filePath), mimeType, Path.GetFileName(filePath));
            
            // Compress the content stream
            var compressedStream = new MemoryStream();
            using (var gzip = new GZipStream(compressedStream, CompressionLevel.Optimal))
            {
                using (var fileStream = new FileStream(localPath, FileMode.Open))
                {
                    fileStream.CopyTo(gzip);
                }

                compressedStream.Position = 0;
                return new FileStreamResult(compressedStream, "application/octet-stream")
                {
                    FileDownloadName = Path.GetFileName(localPath)
                };
            }
        }
        private string GetMimeTypeFromFilePath(string filePath)
        {
            if (_contentTypeProvider.TryGetContentType(filePath, out var contentType))
            {
                return contentType;
            }

            return ".bin";
        }
    }
}

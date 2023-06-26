
using System.IO.Compression;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using OMS.WMS.Models.Constants;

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
            var localPath = Path.Combine(_tempFolderPath, fileId);

            var matchingFiles = Directory.GetFiles(_tempFolderPath, $"{fileId}.*");
            //, Path.GetExtension(model.FileName)
            // Get the file's mime type

            string filePath = string.Empty;

            // Check if any files were found 
            if (matchingFiles.Length > 0)
            {
                // Get the first matching file
                filePath = matchingFiles[0];
            }
            else
            {
                return NotFound(fileId);
            }

            var contentType = GetContentType(filePath);

            // Compress the content stream
            var compressedStream = new MemoryStream();
            using (var gzip = new GZipStream(compressedStream, CompressionLevel.Optimal))
            {
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                {
                    fileStream.CopyTo(gzip);
                }
            }

            var resultStream = new MemoryStream(compressedStream.ToArray());

            // Rewind the memory stream to the beginning
            resultStream.Seek(0, SeekOrigin.Begin);

            //return File(resultStream, "application/octet-stream", Path.GetFileName(filePath));
            //return new FileStreamResult(resultStream, contentType)
            //{
            //    FileDownloadName = Path.GetFileName(filePath)
            //};

            //// Return the file as a response
            return File(System.IO.File.ReadAllBytes(filePath), contentType, Path.GetFileName(filePath));


        }

        private string GetContentType(string filePath) 
        {
            if (_contentTypeProvider.TryGetContentType(filePath, out var contentType))
            {
                return contentType;
            }

            return "application/octet-stream";
        }
    }
}

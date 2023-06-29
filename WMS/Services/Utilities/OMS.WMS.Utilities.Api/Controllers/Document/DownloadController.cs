using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadController : ControllerBase 
    {
        private readonly string _tempFolderPath;
        private readonly IFileProvider _fileProvider; 

        public DownloadController(IFileProvider fileProvider)
        {
            _fileProvider = fileProvider; 
            _tempFolderPath = Path.GetTempPath();
        }

        [HttpGet("{fileId}")]
        public IActionResult Get(string fileId)
        {
            var matchingFiles = _fileProvider.GetFiles(_tempFolderPath, $"{fileId}.*");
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

            var contentType = filePath.GetContentTypeFromFilePath();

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
    }
}

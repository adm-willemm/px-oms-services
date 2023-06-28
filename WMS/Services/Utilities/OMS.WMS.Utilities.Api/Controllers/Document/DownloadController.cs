
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadController : CustomController
    {
        private readonly string _tempFolderPath;

        public DownloadController()
        {
            _tempFolderPath = Path.GetTempPath();
        }

        [HttpGet("{fileId}")]
        public IActionResult Get(string fileId)
        {
            //  get document record from file id
            DocumentDto model = new DocumentDto();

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
                return CustomResponse(ApiStatusConstants.NotFound);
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

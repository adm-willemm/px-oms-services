using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Contract;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/document/[controller]")]
    [ApiController]
    public class DownloadController : ControllerBase
    {
        private string _tempFolderPath;
        private readonly IFileProvider _fileProvider;

        public DownloadController(IFileProvider fileProvider)
        {
            _fileProvider = fileProvider;
            _tempFolderPath = Path.GetTempPath();
        }

        [HttpGet("{fileId}")]
        public IActionResult Get(string fileId, FoldersEnum? folder = null)
        {
            if (folder.IsNotNull())
            {
                _tempFolderPath += FolderNameConstants._folderName.GetValueOrDefault(folder); 
            }
            var matchingFiles = _fileProvider.GetFiles(_tempFolderPath, $"{fileId}.*");

            string filePath;

            // Check if any files were found 
            if (matchingFiles.Length > 0)
            {
                // Get the first matching file
                filePath = matchingFiles[0];
            }
            else
            {
                return NotFound(OMSResponse.CustomExistsResponse(null));
            }

            var contentType = filePath.GetContentTypeFromFilePath();

            FileHelper.SetFileStream(filePath);

            return File(System.IO.File.ReadAllBytes(filePath), contentType, Path.GetFileName(filePath));

        }
    }
}

using Microsoft.AspNetCore.Authorization;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/document/[controller]")]
    [ApiController]
    [Authorize]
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

using MediatR;
using OMS.WMS.Utilities.Service.Extensions;
using OMS.WMS.Utilities.Service.Infrastructure.Commands;
using OMS.WMS.Utilities.Service.Query;


namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/document/[controller]")]
    [ApiController]
    public class DownloadController : ControllerBase
    {
        private string _tempFolderPath;
        private readonly IFileProvider _fileProvider;
        private readonly IMediator _mediator;

        public DownloadController(IFileProvider fileProvider,
                    IMediator mediator)
        {
            _fileProvider = fileProvider;
            _tempFolderPath = Path.GetTempPath();
            _mediator = mediator;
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

        [HttpGet, Route("GetDocumentById/{documentId}")]
        public async Task<IActionResult> GetDocumentById(Guid documentId)
        {
            var response = await _mediator.Send(new GetDocumentByIdQuery(documentId));

            DocumentDto document;
            var filePath = string.Empty;
            // Check if any files were found 
            if (response.ResponseData != null)
            {
                document = (DocumentDto)response.ResponseData;
                filePath = document.StorageDirectory;
            }
            else
            {
                return NotFound(OMSResponse.CustomExistsResponse(null));
            }

            var contentType = filePath.GetContentTypeFromFilePath();

            FileHelper.SetFileStream(filePath);

            return File(System.IO.File.ReadAllBytes(filePath), document.MimeType, Path.GetFileName(filePath));
        }

        [HttpPost("UpdateDocumentReference")]
        public async Task<IActionResult> UpdateDocumentReference([FromBody] UpdateDocumentReferenceInputModel request)
        {

            var response = await _mediator.Send(new UpdateCompanyDocumentReferenceCommand(request) { });

            return StatusCode(ApiStatusConstants.OK, response);
        }
    }
}

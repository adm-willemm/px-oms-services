using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Utilities.Api.Contract;
using OMS.WMS.Utilities.Api.DTO.Request.Document;
using OMS.WMS.Utilities.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.Utilities.Api.Controllers.Document
{
    [Route("api/document/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly string _tempFolderPath;
        private readonly IDocumentManagementService _docSvc;

        public UploadController(IDocumentManagementService documentManagementService)
        {
            _tempFolderPath = Path.GetTempPath();
            _docSvc = documentManagementService;
        }

        [HttpPost]
        public IActionResult Upload([FromForm] DocumentUploadDto document)
        {
            if (document?.File?.Length > 0)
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

        [HttpPost("UploadFilesAsZip")]
        [ServiceFilter(typeof(ValidationFilterAttribute))]
        public async Task<IActionResult> UploadFiles([FromForm] DocumentsUploadDto documents)
        {
            var savedFileUrls = await FileHelper.SaveFiles(Guid.NewGuid(), documents.Files!, _tempFolderPath);

            // Create a zip archive of the saved files
            byte[] zipArchiveBytes = await FileHelper.CreateZipArchive(savedFileUrls);

            if (zipArchiveBytes.IsNullOrEmpty())
            {
                return StatusCode(ApiStatusConstants.UnprocessableEntity,
                    "Unable to create a zip of the files, Check that the uploaded files are valid");
            }

            // Generate a unique reference token
            var referenceToken = Guid.NewGuid();
            var zipFileName = $"{referenceToken}.zip";

            var temPath = _tempFolderPath
                + FolderNameConstants._folderName.GetValueOrDefault(documents.FolderName);

            if (!Directory.Exists(temPath))
            {
                Directory.CreateDirectory(temPath);
            }

            // Save the zip archive to local drive
            var zipFilePath = Path.Combine(temPath,
                zipFileName);

            if (zipFilePath.IsNullOrEmpty())
            {
                return StatusCode(ApiStatusConstants.NotFound, "Path does not exist");
            }

            await System.IO.File.WriteAllBytesAsync(zipFilePath, zipArchiveBytes);

            // Perform the mapping in your code
            CreateDocumentInputModel inputModel = documents.Adapt<CreateDocumentInputModel>();
            inputModel.FileName = zipFileName;
            inputModel.StorageDirectory = zipFilePath;
            inputModel.ReferenceNo = referenceToken;

            //To be reviewed
            var uploadResult = await _docSvc.CreateDocumentAsync(inputModel);

            return await ResponseHandler.Success(
                new
                {
                    UploadResponse = uploadResult, 
                    Message = "File zip created and uploaded successfully",
                    ReferenceToken = referenceToken
                });
        }
    }
}

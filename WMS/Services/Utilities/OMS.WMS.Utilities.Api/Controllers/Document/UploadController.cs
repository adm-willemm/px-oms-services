
using MediatR;

namespace OMS.WMS.Utilities.Api.Controllers.Document;

using Service.Extensions;

[Route("api/document/[controller]")]
[ApiController]
public class UploadController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public UploadController(
                IMediator mediator,
                IConfiguration configuration,
                IDocumentManagementService documentManagementService)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpPost("Upload")]
    public async Task<IActionResult> Upload([FromForm] Service.Models.DocumentStorageRequest request)
    {
        //  todo:   validate - reference-id is not empty & also storage-context to be one of the two supported types(dir-paths)!
        //  build root path for ../docs-root-path/companies/{company-id}/
        request.RootPath = request.ReferenceId.EnsureDirPathExists(_configuration.GetValue<string>("docs-root-path"), request.StorageContext.Trim().ToLower());
        var response = await _mediator.Send(new Service.Infrastructure.Commands.UploadDocumentCommand(request) { });

        return StatusCode(ApiStatusConstants.OK, response);
    }

    //[HttpPost]
    //public IActionResult Upload([FromForm] BuildingBlocks.Domain.Models.Request.DocumentUploadRequest document)
    //{
    //    if (document?.File?.Length > 0)
    //    {
    //        // Generate a unique reference token
    //        var referenceToken = Guid.NewGuid();

    //        // Get the file extension from the inbound file's mime type
    //        var fileExtension = document.File.GetFileExtensionFromMimeType();

    //        // Construct the file path using the reference token and file extension
    //        var filePath = Path.Combine(_tempFolderPath, referenceToken + fileExtension);

    //        FileHelper.SaveToStream(document.File, filePath);

    //        // Return the reference token as a response
    //        return Ok(new { ReferenceToken = referenceToken });
    //    }
    //    else
    //    {
    //        return BadRequest();
    //    }
    //}

    //[HttpPost("UploadFilesAsZip")]
    //[ServiceFilter(typeof(ValidationFilter))]
    //public async Task<IActionResult> UploadFiles([FromForm] DocumentUploadDto documents)
    //{
    //    var savedFileUrls = await FileHelper.SaveFiles(Guid.NewGuid(), documents.Files!, _tempFolderPath);

    //    // Create a zip archive of the saved files
    //    byte[] zipArchiveBytes = await FileHelper.CreateZipArchive(savedFileUrls);

    //    if (zipArchiveBytes.IsNullOrEmpty())
    //    {
    //        return StatusCode(ApiStatusConstants.UnprocessableEntity,
    //            "Unable to create a zip of the files, Check that the uploaded files are valid");
    //    }

    //    // Generate a unique reference token
    //    var referenceToken = Guid.NewGuid();
    //    var zipFileName = $"{referenceToken}.zip";

    //    var temPath = _tempFolderPath
    //        + FolderNameConstants._folderName.GetValueOrDefault(documents.FolderId);

    //    if (!Directory.Exists(temPath))
    //    {
    //        Directory.CreateDirectory(temPath);
    //    }

    //    // Save the zip archive to local drive
    //    var zipFilePath = Path.Combine(temPath,
    //        zipFileName);

    //    if (zipFilePath.IsNullOrEmpty())
    //    {
    //        return StatusCode(ApiStatusConstants.NotFound, "Path does not exist");
    //    }

    //    await System.IO.File.WriteAllBytesAsync(zipFilePath, zipArchiveBytes);

    //    // Perform the mapping in your code
    //    CreateDocumentInputModel inputModel = documents.Adapt<CreateDocumentInputModel>();
    //    inputModel.FileName = zipFileName;
    //    inputModel.StorageDirectory = zipFilePath;
    //    inputModel.ReferenceNo = referenceToken;

    //    //To be reviewed
    //    var uploadResult = await _docSvc.CreateDocumentAsync(inputModel);

    //    return await ResponseHandler.Success(
    //        new
    //        {
    //            UploadResponse = uploadResult,
    //            Message = "File zip created and uploaded successfully",
    //            ReferenceToken = referenceToken
    //        });
    //}
}

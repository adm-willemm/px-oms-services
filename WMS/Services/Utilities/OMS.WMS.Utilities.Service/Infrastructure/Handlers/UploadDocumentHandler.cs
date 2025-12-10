
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class UploadDocumentHandler : IRequestHandler<UploadDocumentCommand, Models.DocumentStorageResponse>
{
    private readonly Services.IDocumentService _documentService;

    public UploadDocumentHandler(Services.IDocumentService documentService)
    {
        _documentService = documentService;
    }

    public async Task<Models.DocumentStorageResponse> Handle(UploadDocumentCommand command, CancellationToken cancellationToken)
    {
        foreach (var item in command.request.DocumentStorageItems.ToList())
        {
            try
            {
                string hashId = string.Empty;
                if (TryStoreDocument(command.request.RootPath, item, out hashId))
                {
                    item.HashId = hashId;
                    switch (command.request.StorageContext)
                    {
                        case DocumentUploadContextEnum.Company:
                            var companyDocument = await _documentService.InsertCompanyDocument(command.request.ReferenceId, item);
                            item.ReferenceId = companyDocument.DocumentId;
                            break;

                        case DocumentUploadContextEnum.CRMCase:
                            var crmCaseDocument = await _documentService.InsertCRMCaseDocument(command.request.ReferenceId, item);
                            item.ReferenceId = crmCaseDocument.DocumentId;
                            break;

                        case DocumentUploadContextEnum.JobCard:
                            var crmJobCardDocument = await _documentService.InsertJobCardDocument(command.request.ReferenceId, item);
                            item.ReferenceId = crmJobCardDocument.DocumentId;
                            break;

                        case DocumentUploadContextEnum.JobCardActivityItemResponse:
                            var crmJobCardActivityItemResponseDocument = await _documentService.InsertJobCardActivityItemResponseDocument(command.request.ReferenceId, item);
                            item.ReferenceId = crmJobCardActivityItemResponseDocument.DocumentId;
                            break;

                        case DocumentUploadContextEnum.VehicleFuelSlip:
                            var vehicleFuelSlipDocument = await _documentService.InsertVehicleFuelSlipDocument(command.request.ReferenceId, item);
                            item.ReferenceId = vehicleFuelSlipDocument.DocumentId;
                            break;

                        case DocumentUploadContextEnum.StockTicket:
                            var stockTicketDocument = await _documentService.InsertStockTicketDocument(command.request.ReferenceId, item);
                            item.ReferenceId = stockTicketDocument.DocumentId;
                            break;

                        default: throw new ArgumentException($"Unsupported storage context specified: {(int)command.request.StorageContext} - {command.request.FolderName.ToLower()}");
                    }
                }
                else
                    item.Exception = new InvalidDataException($"Couldn't flush to disk, check the file being uploaded: {item.FileName}");
            }
            catch (Exception ex)
            {
                item.Exception = ex;
            }
        }

        return new Models.DocumentStorageResponse
                            {
                                StorageContext = command.request.StorageContext,
                                ReferenceId = command.request.ReferenceId,
                                DocumentStorageItems = command.request.DocumentStorageItems,
                                HasErrors = !command.request.DocumentStorageItems.Any(item => item.Exception == null)
                            };
    }
    /// <summary>
    /// try flush inbound file to disk server-side.
    /// > assign new guid to reference-id + build full path + generate unique hash-id + save file
    /// </summary>
    /// <param name="rootPath">server-side directory path: .{docs-root-path}\{store-context}\}</param>
    /// <param name="item">doc storage item</param>
    /// <param name="hashId">hashid, output to caller</param>
    /// <returns></returns>
    private bool TryStoreDocument(string rootPath, Models.DocumentStorageItem item, out string hashId)
    {
        hashId = string.Empty;

        if(!string.IsNullOrEmpty(item.Base64Content))
        {
            byte[] fileBytes = Convert.FromBase64String(item.Base64Content);
            item.ReferenceId = Guid.NewGuid();

            item.StorePath = Path.Combine(
                    rootPath,
                    $"{item.ReferenceId.ToString().ToUpper()}",
                    $"{Path.GetFileNameWithoutExtension(item.FileName)}" + $"{Path.GetExtension(item.FileName)}");

            using (var stream = new MemoryStream(fileBytes))
            {
                //  compute hash & reset stream position
                hashId = GenerateDocumentHashId(stream);
                stream.Position = 0;

                Directory.CreateDirectory(Path.GetDirectoryName(item.StorePath));

                //  flush stream to disk!
                using (var fileStream = new FileStream(item.StorePath, FileMode.Create))
                {
                    stream.CopyTo(fileStream);
                }
            }

            return true;
        }

        return false;
    }
    private string GenerateDocumentHashId(Stream fileStream)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var hash = sha256.ComputeHash(fileStream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
    public static void SaveToStream(Stream stream, string filePath)
    {
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            stream.CopyTo(fileStream);
        }
    }
}

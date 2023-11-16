
using OMS.WMS.Utilities.Service.Models;

namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UploadDocumentCommand(DocumentStorageRequest request) : IRequest<DocumentStorageResponse> { }

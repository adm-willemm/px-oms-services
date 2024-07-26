
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateDocumentTypeCommand(BuildingBlocks.Domain.Models.DocumentTypeDto model) : IRequest<OMSResponse> { }
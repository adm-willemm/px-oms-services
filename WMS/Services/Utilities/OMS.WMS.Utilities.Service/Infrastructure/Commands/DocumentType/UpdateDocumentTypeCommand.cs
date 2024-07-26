
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateDocumentTypeCommand(BuildingBlocks.Domain.Models.DocumentTypeDto model) : IRequest<OMSResponse>;
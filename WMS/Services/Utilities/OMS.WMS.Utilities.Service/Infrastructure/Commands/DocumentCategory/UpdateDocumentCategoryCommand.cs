
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateDocumentCategoryCommand(BuildingBlocks.Domain.Models.DocumentCategoryDto model) : IRequest<OMSResponse>;
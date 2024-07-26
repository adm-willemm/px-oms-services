
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateDocumentCategoryCommand(BuildingBlocks.Domain.Models.DocumentCategoryDto model) : IRequest<OMSResponse> { }
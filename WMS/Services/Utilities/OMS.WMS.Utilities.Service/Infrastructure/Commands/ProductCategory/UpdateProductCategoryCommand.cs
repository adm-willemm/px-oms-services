
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateProductCategoryCommand(BuildingBlocks.Domain.Models.ProductCategoryDto model) : IRequest<OMSResponse>;
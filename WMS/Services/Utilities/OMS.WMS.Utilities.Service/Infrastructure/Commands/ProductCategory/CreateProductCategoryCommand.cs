
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateProductCategoryCommand(BuildingBlocks.Domain.Models.ProductCategoryDto model) : IRequest<OMSResponse> { }
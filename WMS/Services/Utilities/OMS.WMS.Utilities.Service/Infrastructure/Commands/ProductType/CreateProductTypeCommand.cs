
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateProductTypeCommand(BuildingBlocks.Domain.Models.ProductTypeDto model) : IRequest<OMSResponse> { }
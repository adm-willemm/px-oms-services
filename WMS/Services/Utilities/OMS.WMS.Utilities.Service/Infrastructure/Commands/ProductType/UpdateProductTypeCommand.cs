
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateProductTypeCommand(BuildingBlocks.Domain.Models.ProductTypeDto model) : IRequest<OMSResponse>;
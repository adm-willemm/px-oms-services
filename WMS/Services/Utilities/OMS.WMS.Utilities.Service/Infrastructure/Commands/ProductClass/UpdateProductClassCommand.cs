
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateProductClassCommand(BuildingBlocks.Domain.Models.ProductClassDto model) : IRequest<OMSResponse>;
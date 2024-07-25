
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateProductClassCommand(BuildingBlocks.Domain.Models.ProductClassDto model) : IRequest<OMSResponse> { }
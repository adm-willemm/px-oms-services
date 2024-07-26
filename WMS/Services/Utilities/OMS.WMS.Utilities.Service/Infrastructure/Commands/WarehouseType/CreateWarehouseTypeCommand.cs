
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record CreateWarehouseTypeCommand(BuildingBlocks.Domain.Models.WarehouseTypeDto model) : IRequest<OMSResponse> { }
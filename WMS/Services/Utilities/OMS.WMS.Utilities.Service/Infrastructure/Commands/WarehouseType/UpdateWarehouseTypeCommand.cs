
namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public record UpdateWarehouseTypeCommand(BuildingBlocks.Domain.Models.WarehouseTypeDto model) : IRequest<OMSResponse>;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;

public record SoftDeleteVehicleRepairCommand(Guid vehicleRepairId, Guid modifiedById) : IRequest<OMSResponse>;
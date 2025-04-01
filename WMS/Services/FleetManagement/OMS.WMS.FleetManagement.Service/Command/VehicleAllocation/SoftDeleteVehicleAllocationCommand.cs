using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;

public record SoftDeleteVehicleAllocationCommand(Guid vehicleAllocationId, Guid modifiedById) : IRequest<OMSResponse>;
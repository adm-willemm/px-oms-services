using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;

public record GetVehicleAllocationByIdQuery(Guid vehicleAllocationId) : IRequest<OMSResponse>;
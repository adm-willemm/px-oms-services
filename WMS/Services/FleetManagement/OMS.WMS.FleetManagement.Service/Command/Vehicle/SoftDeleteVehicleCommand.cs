using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.Vehicles;

public record SoftDeleteVehicleCommand(Guid vehicleId, Guid modifiedById) : IRequest<OMSResponse>;
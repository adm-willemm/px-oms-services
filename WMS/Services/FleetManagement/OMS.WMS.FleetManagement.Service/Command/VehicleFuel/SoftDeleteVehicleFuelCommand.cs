using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;

public record SoftDeleteVehicleFuelCommand(Guid vehicleFuelId, Guid modifiedById) : IRequest<OMSResponse>;
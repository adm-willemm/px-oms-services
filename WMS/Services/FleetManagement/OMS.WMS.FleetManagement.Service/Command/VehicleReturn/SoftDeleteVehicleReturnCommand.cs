using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;

public record SoftDeleteVehicleReturnCommand(Guid vehicleReturnId, Guid modifiedById) : IRequest<OMSResponse>;
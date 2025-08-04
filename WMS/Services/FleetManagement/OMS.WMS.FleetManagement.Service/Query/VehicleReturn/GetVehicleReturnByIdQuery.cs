using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesReturn;

public record GetVehicleReturnByIdQuery(Guid vehicleReturnId) : IRequest<OMSResponse>;
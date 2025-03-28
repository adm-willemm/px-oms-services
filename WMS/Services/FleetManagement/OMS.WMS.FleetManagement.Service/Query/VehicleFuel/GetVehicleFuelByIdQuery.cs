using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesFuel;

public record GetVehicleFuelByIdQuery(Guid vehicleFuelId) : IRequest<OMSResponse>;
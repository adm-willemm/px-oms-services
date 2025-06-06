using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;

public record UpdateVehicleFuelCommand(VehicleFuelDto vehicleFuelDto) : IRequest<OMSResponse>;
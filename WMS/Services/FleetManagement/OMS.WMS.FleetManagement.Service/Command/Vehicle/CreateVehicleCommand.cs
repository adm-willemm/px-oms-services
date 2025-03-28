using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.Vehicles;

public record CreateVehicleCommand(VehicleDto vehicleDto) : IRequest<OMSResponse>;
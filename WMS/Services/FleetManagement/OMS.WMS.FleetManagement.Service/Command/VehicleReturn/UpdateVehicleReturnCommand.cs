using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;

public record UpdateVehicleReturnCommand(VehicleReturnDto vehicleReturnDto) : IRequest<OMSResponse>;
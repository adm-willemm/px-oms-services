using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;

public record UpdateVehicleRepairCommand(VehicleRepairDto vehicleRepairDto) : IRequest<OMSResponse>;
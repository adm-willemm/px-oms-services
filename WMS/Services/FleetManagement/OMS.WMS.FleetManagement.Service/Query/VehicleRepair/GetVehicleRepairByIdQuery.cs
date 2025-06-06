using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.FleetManagement.Service.Query.VehicleRepair;

public record GetVehicleRepairByIdQuery(Guid vehicleRepairId) : IRequest<OMSResponse>;
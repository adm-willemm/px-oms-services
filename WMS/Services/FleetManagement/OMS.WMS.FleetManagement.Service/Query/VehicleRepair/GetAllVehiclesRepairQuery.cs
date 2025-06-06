

using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.VehicleRepair;

public record GetAllVehiclesRepairQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetVehiclesRepairFilter filter) : IRequest<OMSResponse>;

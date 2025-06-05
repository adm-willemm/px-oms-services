

using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;

public record GetAllVehiclesAllocationQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetVehiclesAllocationFilter filter) : IRequest<OMSResponse>;



using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.Vehicles;

public record GetAllVehiclesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetVehiclesFilter filter) : IRequest<OMSResponse>;

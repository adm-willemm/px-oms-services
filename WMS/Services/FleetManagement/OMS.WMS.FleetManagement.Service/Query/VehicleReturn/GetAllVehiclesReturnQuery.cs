

using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesReturn;

public record GetAllVehiclesReturnQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetVehiclesReturnFilter filter) : IRequest<OMSResponse>;

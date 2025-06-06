

using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.VehiclesFuel;

public record GetAllVehiclesFuelQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetVehiclesFuelFilter filter) : IRequest<OMSResponse>;

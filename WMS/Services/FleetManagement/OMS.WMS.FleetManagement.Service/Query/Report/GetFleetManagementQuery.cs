

using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.Report;

public record GetFleetManagementQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, GetFleetManagementFilter filter) : IRequest<OMSResponse>;



using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.FleetManagement.Data.Filters;

namespace OMS.WMS.FleetManagement.Service.Query.Report;

public record GetPrintFleetManagementQuery(GetFleetManagementFilter filter) : IRequest<OMSResponse>;

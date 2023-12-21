using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard
{
    public record GetJobCardsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Filters.GetJobCardsFilter Filter) : IRequest<OMSResponse> { }
}


using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query
{
    public record GetAllContactsDetailsPersonsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetContactsDetailsFilter Filter) : IRequest<OMSResponse>{}
}
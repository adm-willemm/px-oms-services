using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query
{
    public record GetAllPersonsQuery (BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetPersonsFilter Filter) : IRequest<OMSResponse>{}
}
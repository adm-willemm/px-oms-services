using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query
{
    public record GetContactDetailByIdQuery(Guid Id) : IRequest<OMSResponse>{}
}
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query
{
    public record GetContactDetailAuditByIdAndVersionIdQuery(Guid Id, int VersionId) : IRequest<OMSResponse>{}
}
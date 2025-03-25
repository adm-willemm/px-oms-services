
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query;

public record DeletePersonQuery(Guid personId) : IRequest<OMSResponse>;
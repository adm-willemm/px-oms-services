using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Commands;

public record SoftDeletePersonCommand(Guid personId, Guid modifiedById) : IRequest<OMSResponse>;
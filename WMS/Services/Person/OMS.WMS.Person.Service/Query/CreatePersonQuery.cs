
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query;

public record CreatePersonQuery(BuildingBlocks.Domain.Models.PersonDto model) : IRequest<OMSResponse>;
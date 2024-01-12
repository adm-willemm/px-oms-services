
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query;

public record CreateContactDetailQuery(BuildingBlocks.Domain.Models.ContactDetailDto model) : IRequest<OMSResponse>;

using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Person.Service.Query;

public record AddPersonToCompanyQuery(Guid personId, Guid companyId) : IRequest<OMSResponse>;
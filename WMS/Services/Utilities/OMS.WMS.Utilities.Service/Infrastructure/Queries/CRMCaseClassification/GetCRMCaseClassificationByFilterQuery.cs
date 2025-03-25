using BuildingBlocks.Domain.Filters;

namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseClassificationByFilterQuery(GetCRMCaseClassificationFilter filter) : IRequest<OMSResponse>;

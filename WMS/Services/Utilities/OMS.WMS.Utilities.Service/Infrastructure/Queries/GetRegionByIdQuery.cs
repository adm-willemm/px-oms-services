namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetRegionByIdQuery(Guid Id) : IRequest<OMSResponse>;

namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetProductTypeByIdQuery(int Id) : IRequest<OMSResponse>;

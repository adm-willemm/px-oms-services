namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetProductCategoryByIdQuery(int Id) : IRequest<OMSResponse>;

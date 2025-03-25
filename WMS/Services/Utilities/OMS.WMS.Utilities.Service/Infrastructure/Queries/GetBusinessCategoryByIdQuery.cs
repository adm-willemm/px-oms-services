namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetBusinessCategoryByIdQuery(int Id) : IRequest<OMSResponse>;

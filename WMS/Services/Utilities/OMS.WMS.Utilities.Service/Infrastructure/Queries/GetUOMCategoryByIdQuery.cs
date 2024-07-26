namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetUOMCategoryByIdQuery(int Id) : IRequest<OMSResponse>;

namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllActiveCaseRequestTypeByCategoryIdQuery(int CategoryId) : IRequest<OMSResponse>;

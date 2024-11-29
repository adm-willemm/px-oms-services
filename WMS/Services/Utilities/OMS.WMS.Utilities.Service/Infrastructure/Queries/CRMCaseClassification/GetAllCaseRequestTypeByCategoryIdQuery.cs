namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllCaseRequestTypeByCategoryIdQuery(int CategoryId) : IRequest<OMSResponse>;

namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQuery(int CategoryId, int RequestTypeId) : IRequest<OMSResponse>;

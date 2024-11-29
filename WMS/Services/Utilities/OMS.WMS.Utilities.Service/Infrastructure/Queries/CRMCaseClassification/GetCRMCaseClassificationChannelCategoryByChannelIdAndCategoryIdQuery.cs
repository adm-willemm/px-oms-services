namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQuery(int ChannelId, int CategoryId) : IRequest<OMSResponse>;

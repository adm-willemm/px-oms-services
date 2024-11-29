namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllCaseCategoryByChannelIdQuery(int ChannelId) : IRequest<OMSResponse>;

namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetAllActiveCaseCategoryByChannelIdQuery(int ChannelId) : IRequest<OMSResponse>;

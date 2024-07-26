namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetB2BChannelByIdQuery(int Id) : IRequest<OMSResponse>;

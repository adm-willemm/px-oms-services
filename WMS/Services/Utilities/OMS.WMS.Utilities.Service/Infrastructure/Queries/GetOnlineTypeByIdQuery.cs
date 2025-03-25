namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetOnlineTypeByIdQuery(int Id) : IRequest<OMSResponse>;

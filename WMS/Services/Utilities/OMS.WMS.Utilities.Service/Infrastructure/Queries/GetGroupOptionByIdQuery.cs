namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetGroupOptionByIdQuery(int Id) : IRequest<OMSResponse>;

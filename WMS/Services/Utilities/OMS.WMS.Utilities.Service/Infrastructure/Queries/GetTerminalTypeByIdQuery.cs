namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetTerminalTypeByIdQuery(int Id) : IRequest<OMSResponse>;

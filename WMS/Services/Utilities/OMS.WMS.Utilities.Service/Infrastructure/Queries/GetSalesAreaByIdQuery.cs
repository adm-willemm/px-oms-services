namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetSalesAreaByIdQuery(int Id) : IRequest<OMSResponse>;

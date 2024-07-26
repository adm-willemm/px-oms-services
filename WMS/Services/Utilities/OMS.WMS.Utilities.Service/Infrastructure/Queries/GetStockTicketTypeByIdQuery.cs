namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStockTicketTypeByIdQuery(int Id) : IRequest<OMSResponse>;

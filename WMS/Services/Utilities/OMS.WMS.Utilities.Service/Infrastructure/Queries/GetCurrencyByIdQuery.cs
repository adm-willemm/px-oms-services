namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCurrencyByIdQuery(int Id) : IRequest<OMSResponse>;

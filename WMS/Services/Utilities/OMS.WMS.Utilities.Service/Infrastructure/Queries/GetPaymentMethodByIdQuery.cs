namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetPaymentMethodByIdQuery(int Id) : IRequest<OMSResponse>;

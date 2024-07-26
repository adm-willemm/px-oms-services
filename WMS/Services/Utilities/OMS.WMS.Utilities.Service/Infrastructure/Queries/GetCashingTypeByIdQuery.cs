namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCashingTypeByIdQuery(int Id) : IRequest<OMSResponse>;

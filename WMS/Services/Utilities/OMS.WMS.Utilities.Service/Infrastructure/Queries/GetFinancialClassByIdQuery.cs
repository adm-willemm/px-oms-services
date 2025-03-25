namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetFinancialClassByIdQuery(int Id) : IRequest<OMSResponse>;

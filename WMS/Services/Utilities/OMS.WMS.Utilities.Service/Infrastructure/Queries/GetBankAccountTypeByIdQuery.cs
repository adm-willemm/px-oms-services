namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetBankAccountTypeByIdQuery(int Id) : IRequest<OMSResponse>;

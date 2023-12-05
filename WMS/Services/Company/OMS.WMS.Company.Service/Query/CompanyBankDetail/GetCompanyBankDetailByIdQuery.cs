
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record GetCompanyBankDetailByIdQuery(Guid Id) : IRequest<OMSResponse> { }
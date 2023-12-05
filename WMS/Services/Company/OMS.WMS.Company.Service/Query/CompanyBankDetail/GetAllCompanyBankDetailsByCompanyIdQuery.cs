
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record GetAllCompanyBankDetailsByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse> { }

namespace OMS.WMS.Company.Service.Query.BankDetail;

public record GetAllBankBranchesByBankIdQuery(int BankId) : IRequest<OMSResponse> { }
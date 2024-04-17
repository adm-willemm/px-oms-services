namespace OMS.WMS.Company.Service.Query.BankBranch;

public record GetBankBranchesByBankIdQuery(int BankId) : IRequest<OMSResponse>;

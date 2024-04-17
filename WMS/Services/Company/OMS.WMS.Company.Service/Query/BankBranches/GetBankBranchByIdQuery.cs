namespace OMS.WMS.Company.Service.Query.BankBranch;

public record GetBankBranchByIdQuery(int Id) : IRequest<OMSResponse>;

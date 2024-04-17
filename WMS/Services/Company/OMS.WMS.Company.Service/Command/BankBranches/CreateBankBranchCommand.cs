
namespace OMS.WMS.Company.Service.Command.BankBranch;

public record CreateBankBranchCommand(BuildingBlocks.Domain.Models.BankBranchDto model) : IRequest<OMSResponse> { }

namespace OMS.WMS.Company.Service.Command.BankBranch;

public record UpdateBankBranchCommand(BuildingBlocks.Domain.Models.BankBranchDto model) : IRequest<OMSResponse>;
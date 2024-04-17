
using BuildingBlocks.Domain.Models;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IBankBranchService
{
    Task<BankBranch> CreateBankBranch(BankBranch model);

    Task<bool> UpdateBankBranch(BankBranch model);

    Task<BankBranch> GetBankBranchById(int id);

    Task<BankBranch> GetBankBranchByBankIdAndBranchCode(int bankId, string branchCode);

    Task<IEnumerable<BankBranch>> GetBankBranchesByBankId(int bankId);
}
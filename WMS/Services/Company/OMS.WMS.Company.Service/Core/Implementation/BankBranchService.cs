using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Data;
using System.Linq.Expressions;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class BankBranchService : IBankBranchService
{

    private readonly IRepositoryService<BankBranch> _bankBranch;
    private readonly OMSWMSDbContext _context;
    public BankBranchService(IRepositoryService<BankBranch> bankBranch, OMSWMSDbContext dbContext)
    {
        _bankBranch = bankBranch;
        _context = dbContext;
    }

    public async Task<BankBranch> CreateBankBranch(BankBranch model)
     => await _bankBranch.InsertAsync(model);

    public async Task<bool> UpdateBankBranch(BankBranch model)
     => await _bankBranch.UpdateAsync(model);

    public async Task<BankBranch> GetBankBranchById(int id)
     => await _bankBranch.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.ExtendBankBranchIncludes());

    public async Task<BankBranch> GetBankBranchByBankIdAndBranchCode(int bankId, string branchCode)
     => await _bankBranch.GetSingleAsync(filter: x => x.BankId == bankId && x.Code == branchCode);


    public async Task<IEnumerable<BankBranch>> GetBankBranchesByBankId(int bankId)
    => await _bankBranch.GetAsync(filter: x => x.BankId == bankId, includeFunc: query => query.ExtendBankBranchIncludes());
}
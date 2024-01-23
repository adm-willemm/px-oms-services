using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OMS.WMS.Company.Data.Filters;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    private readonly IRepositoryService<RetailerTeller> _repositoryTeller;
    private readonly IRepositoryService<RetailerTerminal> _repositoryTerminal;
    private readonly IRepositoryService<RetailerStatus> _repositoryStatus;
    private readonly IRepositoryService<ITCRiskType> _itcRepository;
    private readonly IRepositoryService<CashingType> _repositoryCashingType;
    private readonly IRepositoryService<OnlineType> _repositoryOnlineType;    
    private readonly OMSWMSDbContext _context;
    private ICompanyDeltaService _companyDeltaService;
    public RetailerService(
                IRepositoryService<RetailerProfile> repository, 
                IRepositoryService<RetailerTeller> repositoryTeller, 
                IRepositoryService<RetailerTerminal> repositoryTerminal, 
                OMSWMSDbContext context,
                IRepositoryService<RetailerStatus> repositoryStatus, 
                IRepositoryService<ITCRiskType> repositoryITC, 
                IRepositoryService<OnlineType> respositoryOnlineType, 
                IRepositoryService<CashingType> repositoryCashingType, 
                ICompanyDeltaService companyDeltaService)
    {
        _context = context;
        _repository = repository;
        _repositoryTeller = repositoryTeller;
        _repositoryTerminal = repositoryTerminal;
        _repositoryStatus = repositoryStatus;
        _itcRepository = repositoryITC;
        _repositoryOnlineType = respositoryOnlineType;
        _repositoryCashingType = repositoryCashingType;        
        _companyDeltaService = companyDeltaService;
    }

    public async Task<Tuple<List<RetailerProfile>, int>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerProfileFilter filter)
    {
        var response = _context.RetailerProfiles.AsQueryable();

        if (filter.IsNotNull())
        {
            if (!string.IsNullOrEmpty(filter.RetailerId))
                response.Where(e => e.RetailerId == filter.RetailerId);

            if (filter.RetailerTypeId > 0)
                response.Where(e => e.RetailerTypeId == filter.RetailerTypeId);
            
            if (filter.Status.HasValue)
                response.Where(e => e.IsActive == filter.Status);
        }

        var itemCount = await response.CountAsync();

        response.Include(e => e.RetailerType).Include(e => e.StoreTypeNavigation).Include(e => e.FinancialClass).Include(e => e.Company);
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Tuple.Create(result, itemCount);
    }

    public async Task<PageData<RetailerTeller>> GetRetailerTellersByCompanyId(Guid retailerId, int page, int pageSize)
    {
        var response = _context.RetailerTellers.AsQueryable();
        response = response.Where(x => x.CompanyId == retailerId);

        var itemCount = await response.CountAsync();
       
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PageData<RetailerTeller> { TotalCount = itemCount, EntityData = result };
    }

    public async Task<RetailerProfile> GetRetailerProfileByRetailerId(string retailerId)
        => await _repository.GetSingleAsync(filter: x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerProfileById(Guid id)
        => await _repository.GetSingleAsync(filter: x => x.CompanyId == id, includeFunc: query => query.Include(x => x.Company).Include(x => x.ITCRiskType).Include(x => x.OnlineType));

    public async Task<RetailerTeller> GetRetailerTellerByTellerNumber(string tellerNumber)
        => await _repositoryTeller.GetSingleAsync(filter: x => x.TellerNumber == tellerNumber);

    public async Task<RetailerTerminal> GetRetailerTerminalByTerminalNumber(string terminalNumber)
        => await _repositoryTerminal.GetSingleAsync(filter: x => x.TerminalNumber == terminalNumber);

    public async Task<RetailerTerminal> GetRetailerTerminalById(Guid terminalId)
        => await _repositoryTerminal.GetSingleAsync(filter: x => x.Id == terminalId, includeFunc: query => query.Include(x => x.Company).Include(x => x.TerminalType));

    public async Task<RetailerProfile> CreateRetailerProfile(RetailerProfile model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repository.InsertAsync(model);
    }
        
    public async Task<RetailerTeller> CreateRetailerTeller(RetailerTeller model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repositoryTeller.InsertAsync(model);
    }        

    public async Task<RetailerTeller> GetRetailerTellerById(Guid id, Guid retailerId)
        => await _repositoryTeller.GetSingleAsync(filter: x => x.Id == id && x.CompanyId == retailerId);

    public async Task<bool> UpdateRetailerTeller(RetailerTeller model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repositoryTeller.UpdateAsync(model);
    }        

    public async Task<bool> UpdateRetailerTerminal(RetailerTerminal model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repositoryTerminal.UpdateAsync(model);
    }        

    public async Task<RetailerTerminal> CreateRetailerTerminal(RetailerTerminal model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repositoryTerminal.InsertAsync(model);
    }        

    public async Task<IEnumerable<ITCRiskType>> GetITCRiskTypes()
        => await _itcRepository.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<CashingType>> GetCashingTypes()
        => await _repositoryCashingType.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<OnlineType>> GetOnlineTypes()
        => await _repositoryOnlineType.GetAsync(filter: e => e.IsActive);

    public async Task<PageData<RetailerTerminal>> GetRetailerTerminalsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = _context.RetailerTerminals.AsQueryable();
        response = response.Where(x => x.CompanyId == companyId);
        var itemCount = await response.CountAsync();

        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PageData<RetailerTerminal> { TotalCount = itemCount, EntityData = result };
    }
    public async Task<RetailerTerminal> GetRetailerTerminalByRetailerTellerId(Guid tellerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetSingleAsync(filter: x => x.RetailerTellerId == tellerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }
    public async Task<RetailerTerminal> GetRetailerTerminalByRetailerId(Guid tellerId, Guid retailerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetSingleAsync(filter: x => x.RetailerTellerId == tellerId && x.CompanyId == retailerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }

    public async Task<bool> UpdateRetailerProfile(RetailerProfile model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = Guid.Empty, Modified = DateTime.Now });
        return await _repository.UpdateAsync(model);
    }        

    public async Task<IEnumerable<RetailerStatus>> GetRetailerProfileStatuses()
        => await _repositoryStatus.GetAsync(filter: x => x.IsActive);

    public async Task<RetailerTeller> GetRetailerTellerById(Guid id)
       => await _repositoryTeller.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.Include(x => x.Company));
}
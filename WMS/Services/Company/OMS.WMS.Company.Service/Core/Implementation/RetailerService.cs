using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Requests.Retailer;
using OMS.WMS.Company.Data.Requests.Retailers;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    private readonly IRepositoryService<RetailerTeller> _repositoryTeller;
    private readonly IRepositoryService<RetailerTerminal> _repositoryTerminal;
    private readonly IRepositoryService<RetailerStatus> _repositoryStatus;
    private readonly OMSWMSDbContext _context;
    public RetailerService(IRepositoryService<RetailerProfile> repository, IRepositoryService<RetailerTeller> repositoryTeller, IRepositoryService<RetailerTerminal> repositoryTerminal, OMSWMSDbContext context,
        IRepositoryService<RetailerStatus> repositoryStatus)
    {
        _context = context;
        _repository = repository;
        _repositoryTeller = repositoryTeller;
        _repositoryTerminal = repositoryTerminal;
        _repositoryStatus = repositoryStatus;
    }

    public async Task<Tuple<List<RetailerProfile>, int>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerFilter getRetailerFilter)
    {
        var response = _context.RetailerProfiles.AsQueryable();

        if (getRetailerFilter.IsNotNull())
        {
            if (!string.IsNullOrEmpty(getRetailerFilter.RetailerId))
                response.Where(e => e.RetailerId == getRetailerFilter.RetailerId);

            if (getRetailerFilter.RetailerTypeId > 0)
                response.Where(e => e.RetailerTypeId == getRetailerFilter.RetailerTypeId);
            
            if (getRetailerFilter.Status.HasValue)
                response.Where(e => e.IsActive == getRetailerFilter.Status);
        }

        var itemCount = await response.CountAsync();

        response.Include(e => e.RetailerType).Include(e => e.StoreTypeNavigation).Include(e => e.FinancialClass).Include(e => e.Company);
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Tuple.Create(result, itemCount);
    }

    public async Task<Tuple<List<RetailerTeller>, int>> GetRetailerTellersByCompanyId(Guid retailerId, int page, int pageSize)
    {
        var response = _context.RetailerTellers.AsQueryable();
        response = response.Where(x => x.CompanyId == retailerId);

        var itemCount = await response.CountAsync();
       
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Tuple.Create(result, itemCount);
    }

    public async Task<RetailerProfile> GetRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.CompanyId == id);

    public async Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber)
    => await _repositoryTeller.GetAsync(x => x.TellerNumber == tellerNumber);

    public async Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber)
    => await _repositoryTerminal.GetAsync(x => x.TerminalNumber == terminalNumber);

    public async Task<RetailerTerminal> GetTerminalById(Guid terminalId)
    => await _repositoryTerminal.GetAsync(x => x.Id == terminalId);

    public async Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest)
    => await _repository.InsertAsync(createRetailerProfileRequest.Adapt<RetailerProfile>());

    public async Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest)
    => await _repositoryTeller.InsertAsync(createTellerRequest.Adapt<RetailerTeller>());

    public async Task<RetailerTeller> GetTellerById(Guid id, Guid retailerId)
    => await _repositoryTeller.GetAsync(x => x.Id == id && x.CompanyId == retailerId);

    public async Task<bool> UpdateTeller(RetailerTeller teller)
        => await _repositoryTeller.UpdateAsync(teller);

    public async Task<bool> UpdateTerminal(RetailerTerminal terminal)
    => await _repositoryTerminal.UpdateAsync(terminal);

    public async Task<RetailerTerminal> CreateTerminal(RetailerTerminal retailerTerminal)
    => await _repositoryTerminal.InsertAsync(retailerTerminal);

    public async Task<Tuple<List<RetailerTerminal>, int>> GetRetailerTerminalsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = _context.RetailerTerminals.AsQueryable();
        response = response.Where(x => x.CompanyId == companyId);
        var itemCount = await response.CountAsync();

        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Tuple.Create(result, itemCount);
    }
    public async Task<RetailerTerminal> GetTerminalByRetailerTellerId(Guid tellerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetAsync(x => x.RetailerTellerId == tellerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }
    public async Task<RetailerTerminal> GetTerminalByRetailerId(Guid tellerId, Guid retailerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetAsync(x => x.RetailerTellerId == tellerId && x.CompanyId == retailerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }

    public async Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile)
    => await _repository.UpdateAsync(retailerProfile);

    public async Task<IEnumerable<RetailerStatus>> GetAllRetailerStatus()
    => await _repositoryStatus.GetAllAsync(x => x.IsActive);
}
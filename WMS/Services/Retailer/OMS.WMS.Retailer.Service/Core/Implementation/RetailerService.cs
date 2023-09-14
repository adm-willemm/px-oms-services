using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    private readonly IRepositoryService<RetailerTeller> _repositoryTeller;
    private readonly IRepositoryService<RetailerTerminal> _repositoryTerminal;
    private readonly OMSWMSDbContext _context;
    public RetailerService(IRepositoryService<RetailerProfile> repository, IRepositoryService<RetailerTeller> repositoryTeller, IRepositoryService<RetailerTerminal> repositoryTerminal, OMSWMSDbContext context)
    {
        _context = context;
        _repository = repository;
        _repositoryTeller = repositoryTeller;
        _repositoryTerminal = repositoryTerminal;
    }


    public async Task<IEnumerable<RetailerProfile>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerFilter getRetailerFilter)
    {
        var response = _context.RetailerProfiles.AsQueryable();

        if (getRetailerFilter.IsNotNull())
        {
            if (!string.IsNullOrEmpty(getRetailerFilter.RetailerId))
                response.Where(e => e.RetailerId == getRetailerFilter.RetailerId);

            if (getRetailerFilter.RetailerStatusId > 0)
                response.Where(e => e.RetailerStatusId == getRetailerFilter.RetailerStatusId);

            if (getRetailerFilter.RetailerTypeId > 0)
                response.Where(e => e.RetailerTypeId == getRetailerFilter.RetailerTypeId);

           response.Where(e => e.IsActive == getRetailerFilter.Status);
        }  

       // await response.Include(e => e.RetailerType).Include(e => e.StoreTypeNavigation).Include(e => e.FinancialClass).Include(e => e.Company).ToArrayAsync();
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<IEnumerable<RetailerTeller>> GetRetailerTellersByRetailerId(Guid retailerId)
    {
        var response = _context.RetailerTellers.AsQueryable();
        response.Where(x => x.RetailerId == retailerId);
        return await response.ToArrayAsync();
    }

    public async Task<RetailerProfile> GetRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.CompanyId == id);

    public async Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber)
    => await _repositoryTeller.GetAsync(x => x.TellerNumber == tellerNumber);

    public async Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber)
    => await _repositoryTerminal.GetAsync(x => x.TerminalNumber == terminalNumber);

    public async Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest, Guid companyId)
    => await _repository.InsertAsync(createRetailerProfileRequest.ToRetailerDb(companyId));

    public async Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest, Guid retailerId)
    => await _repositoryTeller.InsertAsync(createTellerRequest.ToRetailerTellerDto(retailerId).Adapt<RetailerTeller>());

    public async Task<RetailerTeller> GetTellerById(Guid id, Guid retailerId)
    => await _repositoryTeller.GetAsync(x => x.Id == id && x.RetailerId == retailerId);

    public async Task<bool> UpdateTeller(RetailerTeller teller)
        => await _repositoryTeller.UpdateAsync(teller);

    public async Task<bool> UpdateTerminal(RetailerTerminal terminal)
    => await _repositoryTerminal.UpdateAsync(terminal);

    public async Task<RetailerTerminal> CreateTerminal(RetailerTerminal retailerTerminal)
    => await _repositoryTerminal.InsertAsync(retailerTerminal);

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
        var terminal = await _repositoryTerminal.GetAsync(x => x.RetailerTellerId == tellerId && x.RetailerId == retailerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }

    public async Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile)
    => await _repository.UpdateAsync(retailerProfile);
}
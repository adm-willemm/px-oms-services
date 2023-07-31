using BuildingBlocks.Domain.Entities;
using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    private readonly IRepositoryService<RetailerTeller> _repositoryTeller;
    private readonly IRepositoryService<RetailerTerminal> _repositoryTerminal;
    public RetailerService(IRepositoryService<RetailerProfile> repository, IRepositoryService<RetailerTeller> repositoryTeller, IRepositoryService<RetailerTerminal> repositoryTerminal)
    {
        _repository = repository;
        _repositoryTeller = repositoryTeller;
        _repositoryTerminal = repositoryTerminal;
    }


    public async Task<IEnumerable<RetailerProfile>> GetAllRetailerProfiles(int page, int pageSize)
    => await _repository.GetAllAsync(page: page, pageSize:pageSize, filter: null);

    public async Task<RetailerProfile> GetRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.CompanyId == id);

    public async Task<RetailerTeller> GetTellerByTellerNumber(string tellerNumber)
    => await _repositoryTeller.GetAsync(x => x.TellerNumber == tellerNumber);

    public async Task<RetailerTerminal> GetTerminalByTerminalNumber(string terminalNumber)
    => await _repositoryTerminal.GetAsync(x => x.TerminalNumber == terminalNumber);

    public async Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest, Guid companyId)
    => await _repository.InsertAsync(createRetailerProfileRequest.ToRetailerDto(companyId).Adapt<RetailerProfile>());

    public async Task<RetailerTeller> CreateTeller(CreateTellerRequest createTellerRequest, Guid retailerId)
    => await _repositoryTeller.InsertAsync(createTellerRequest.ToRetailerTellerDto(retailerId).Adapt<RetailerTeller>());

    public async Task<RetailerTerminal> CreateTerminal(CreateTerminalRequest createTerminalRequest, Guid retailerId)
    => await _repositoryTerminal.InsertAsync(createTerminalRequest.ToRetailerTerminalDto(retailerId).Adapt<RetailerTerminal>());

    public async Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile)
    => await _repository.UpdateAsync(retailerProfile);
}
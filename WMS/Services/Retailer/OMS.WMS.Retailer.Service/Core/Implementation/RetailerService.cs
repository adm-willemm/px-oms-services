using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Requests.Retailer;
using OMS.WMS.Retailer.Data.Requests.Retailers;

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

    public async Task<RetailerProfile> GetRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.CompanyId == id);

    public async Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest)
    => await _repository.InsertAsync(createRetailerProfileRequest.ToRetailerDto().Adapt<RetailerProfile>());

    public async Task<bool> CreateTeller(List<CreateTellerRequest> createTellerRequest, Guid retailerId)
    => await _repositoryTeller.InsertBulkAsync(createTellerRequest.ToRetailerTellerDto(retailerId).Adapt<List<RetailerTeller>>());

    public async Task<bool> CreateTerminal(List<CreateTerminalRequest> createTerminalRequest, Guid retailerId)
    => await _repositoryTerminal.InsertBulkAsync(createTerminalRequest.ToRetailerTerminalDto(retailerId).Adapt<List<RetailerTerminal>>());

    public async Task<bool> UpdateRetailerProfileStatus(int retailerStatusId, Guid retailerId)
    {
        var result = await _repository.GetAsync(x => x.CompanyId == retailerId);
        if (result.IsNull())
            return false;

        result.RetailerStatusId = retailerStatusId;
        return await _repository.UpdateAsync(result);
    }

    public async Task<bool> UpdateRetailerProfile(RetailerProfile retailerProfile)
    => await _repository.UpdateAsync(retailerProfile);
}
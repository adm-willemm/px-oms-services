using Mapster;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Requests;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    public RetailerService(IRepositoryService<RetailerProfile> repository)
    {
        _repository = repository;
    }

    public async Task<RetailerProfile> GetRetailerByRetailerId(string retailerId)
    => await _repository.GetAsync(x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerById(Guid id)
    => await _repository.GetAsync(x => x.CompanyId == id);

    public async Task<RetailerProfile> CreateRetailerProfile(CreateRetailerProfileRequest createRetailerProfileRequest)
    {
        var retailerProfileDto = createRetailerProfileRequest.ToRetailerDto();
        return await _repository.InsertAsync(retailerProfileDto.Adapt<RetailerProfile>());
    }
}
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Data;
using Mapster;
using BuildingBlocks.Infrastructure.ExtensionsManager;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class CompanyService : ICompanyService
{
    private readonly IRepositoryService<Company> _repository;
    public CompanyService(IRepositoryService<Company> repository)
    {
        _repository = repository;    
    }

    public async Task<Company> CreateCompany(CreateCompanyRequest createCompanyRequest)
    => await _repository.InsertAsync(createCompanyRequest.ToCompanyDto().Adapt<Company>());

    public async Task<bool> DisableCompany(Company company)
    {
        if (!await _repository.UpdateAsync(company))
            return false;
        return true;
    }

    public async Task<IEnumerable<Company>> GetAllCompanies()
    => await _repository.GetAllAsync();

    public async Task<Company> GetCompanyById(Guid id)
    => await _repository.GetAsync(x => x.Id == id);

    public async Task<Company> GetCompanyByRegistrationId(string regId)
    => await _repository.GetAsync(x => x.CKRegNo == regId);
}
namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class CompanyService : ICompanyService
{
    private readonly IRepositoryService<Company> _repository;
    public CompanyService(IRepositoryService<Company> repository)
    {
        _repository = repository;    
    }

    public async Task<Company> GetCompanyById(Guid id)
    => await _repository.GetAsync(x => x.Id == id);

    public async Task<Company> GetCompanyByRegistrationId(string regId)
    => await _repository.GetAsync(x => x.CKRegNo == regId);
}
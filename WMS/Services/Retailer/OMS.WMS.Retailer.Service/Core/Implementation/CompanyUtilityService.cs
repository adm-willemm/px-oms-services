namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class CompanyUtilityService : ICompanyUtilityService
{
    private readonly IRepositoryService<Designation> _designationRepositoryService;
    private readonly IRepositoryService<Gender> _genderRepositoryService;
    private readonly IRepositoryService<Title> _titleRepositoryService;
    public CompanyUtilityService(IRepositoryService<Designation> designationRepositoryService,
        IRepositoryService<Gender> genderRepositoryService, IRepositoryService<Title> titleRepositoryService)
    {
        _designationRepositoryService = designationRepositoryService;
        _genderRepositoryService = genderRepositoryService;
        _titleRepositoryService = titleRepositoryService;
    }

    public async Task<IEnumerable<Designation>> GetDesignation()
    => await _designationRepositoryService.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<Gender>> GetGender()
    => await _genderRepositoryService.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<Title>> GetTitle()
   => await _titleRepositoryService.GetAllAsync(x => x.IsActive);
}
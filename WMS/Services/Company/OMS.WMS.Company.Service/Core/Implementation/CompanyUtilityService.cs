namespace OMS.WMS.Company.Service.Core.Implementation;

public class CompanyUtilityService : ICompanyUtilityService
{
    private readonly IRepositoryService<Designation> _designationRepositoryService;
    private readonly IRepositoryService<Gender> _genderRepositoryService;
    private readonly IRepositoryService<Title> _titleRepositoryService;
    private readonly IRepositoryService<Route> _routeRepositoryService;
    public CompanyUtilityService(IRepositoryService<Designation> designationRepositoryService,
        IRepositoryService<Gender> genderRepositoryService, IRepositoryService<Title> titleRepositoryService,
        IRepositoryService<Route> routeRepositoryService)
    {
        _designationRepositoryService = designationRepositoryService;
        _genderRepositoryService = genderRepositoryService;
        _titleRepositoryService = titleRepositoryService;
        _routeRepositoryService = routeRepositoryService;
    }

    public async Task<IEnumerable<Designation>> GetDesignation()
        => await _designationRepositoryService.GetAsync(filter: x => x.IsActive);

    public async Task<IEnumerable<Gender>> GetGender()
        => await _genderRepositoryService.GetAsync(filter: x => x.IsActive);

    public async Task<IEnumerable<Route>> GetRoutes()
        => await _routeRepositoryService.GetAsync(filter: x => x.IsActive);

    public async Task<IEnumerable<Title>> GetTitle()
        => await _titleRepositoryService.GetAsync(filter: x => x.IsActive);
}
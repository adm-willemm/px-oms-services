using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmAddonsService : ICrmAddonsService
{
    private readonly IRepositoryService<CRMCaseCategory> _caseCatRepository;
    private readonly IRepositoryService<CRMCasePriority> _casePriorityRepository;
    private readonly IRepositoryService<CRMCaseProblemReason> _caseProblemReasonRepository;
    private readonly IRepositoryService<CRMCaseProblemType> _caseProblemTypeRepository;
    private readonly IRepositoryService<CRMCaseRequestType> _caseRequestTypeRepository;
    private readonly IRepositoryService<CRMCaseResolutionType> _caseResolutionTypeRepository;
    private readonly IRepositoryService<CRMCaseServiceType> _caseServiceTypeRepository;
    private readonly IRepositoryService<CRMCaseType> _caseTypeRepository;
    private readonly IRepositoryService<JobCardType> _jobCardTypeRepository;
    private readonly IRepositoryService<CRMCaseStatus> _crmCaseStatusRepository;
    private readonly IRepositoryService<JobCardStatus> _jobCardStatusRepository;

    public CrmAddonsService(
        IRepositoryService<CRMCaseCategory> caseCatRepository,
        IRepositoryService<CRMCasePriority> casePriorityRepository,
        IRepositoryService<CRMCaseProblemReason> caseProblemReasonRepository,
        IRepositoryService<CRMCaseProblemType> caseProblemTypeRepository,
        IRepositoryService<CRMCaseRequestType> caseRequestTypeRepository,
        IRepositoryService<CRMCaseResolutionType> caseResolutionTypeRepository,
        IRepositoryService<CRMCaseServiceType> caseServiceTypeRepository,
        IRepositoryService<CRMCaseType> caseTypeRepository,
        IRepositoryService<JobCardType> jobCardTypeRepository,
        IRepositoryService<CRMCaseStatus> crmCaseStatusRepository,
        IRepositoryService<JobCardStatus> jobCardStatusRepository)
    {
        _caseCatRepository = caseCatRepository;
        _casePriorityRepository = casePriorityRepository;
        _caseProblemReasonRepository = caseProblemReasonRepository;
        _caseProblemTypeRepository = caseProblemTypeRepository;
        _caseRequestTypeRepository = caseRequestTypeRepository;
        _caseResolutionTypeRepository = caseResolutionTypeRepository;
        _caseServiceTypeRepository = caseServiceTypeRepository;
        _caseTypeRepository = caseTypeRepository;
        _jobCardTypeRepository = jobCardTypeRepository;
        _crmCaseStatusRepository = crmCaseStatusRepository;
        _jobCardStatusRepository = jobCardStatusRepository;
    }

    public async Task<IEnumerable<CRMCaseCategory>> GetAllCaseCategoriesAsync()
    {
        var data = await _caseCatRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCasePriority>> GetAllCasePrioritiesAsync()
    {
        var data = await _casePriorityRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCaseProblemReason>> GetAllCaseProblemReasonsAsync()
    {
        var data = await _caseProblemReasonRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCaseProblemType>> GetAllCaseProblemTypesAsync()
    {
        var data = await _caseProblemTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCaseRequestType>> GetAllCaseRequestTypesAsync()
    {
        var data = await _caseRequestTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }
    public async Task<IEnumerable<CRMCaseResolutionType>> GetAllCaseResolutionTypesAsync()
    {
        var data = await _caseResolutionTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCaseServiceType>> GetAllCaseServiceTypesAsync()
    {
        var data = await _caseServiceTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<CRMCaseType>> GetAllCaseTypesAsync()
    {
        var data = await _caseTypeRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }
    
    public async Task<IEnumerable<JobCardType>> GetAllJobCardTypesAsync()
    {
        var data = await _jobCardTypeRepository.GetAsync(filter: x => x.IsActive);
        return data; 
    }

    public async Task<IEnumerable<CRMCaseStatus>> GetAllCaseStatusesAsync()
    {
        var data = await _crmCaseStatusRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }

    public async Task<IEnumerable<JobCardStatus>> GetAllJobCardStatusAsync()
    {
        var data = await _jobCardStatusRepository.GetAsync(filter: x => x.IsActive);
        return data;
    }
}
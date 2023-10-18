namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmCaseService : ICrmCaseService
{
    private readonly IRepositoryService<CRMCase> _caseRepository;
    private readonly IRepositoryService<CRMCaseAssignedToTeam> _caseAssignedToTeamRepository;
    private readonly IRepositoryService<CRMCaseAssignedToUser> _caseAssignedToUserRepository;

    public CrmCaseService(IRepositoryService<CRMCase> caseRepository, IRepositoryService<CRMCaseAssignedToTeam> caseAssignedToTeamRepository, IRepositoryService<CRMCaseAssignedToUser> caseAssignedToUserRepository)
    {
        _caseRepository = caseRepository;
        _caseAssignedToTeamRepository = caseAssignedToTeamRepository;
        _caseAssignedToUserRepository = caseAssignedToUserRepository;
    }

    #region Case
    public async Task<SpResponse> CreateCaseAsync(CRMCase crmCase)
    {
        var result = await _caseRepository.CreateAsync(crmCase);
        return result.GetSpCreateResponse<CRMCase>();
    }

    public async Task<SpResponse> UpdateCaseAsync(CRMCase crmCase)
    {
        var result = await _caseRepository.UpdateEntityAsync(crmCase);
        return result.GetSpUpdateResponse<CRMCase>();
    }
    public async Task<SpResponse> DeleteCaseAsync(CRMCase crmCase)
    {
        var result = await _caseRepository.UpdateEntityAsync(crmCase);
        return result.GetSpDeleteResponse<CRMCase>();
    }

    public async Task<CRMCase?> GetCaseByIdAsync(Guid caseId)
    {
        Expression<Func<CRMCase, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.Id == caseId);

        // Include related entities in the query
        var crmCase = await _caseRepository.GetByIdAsync(
            filter,
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company,CompanyAddress,CompanyContactPerson"
        );
        return crmCase;
    }

    public async Task<PageData<CRMCase>> GetCasesByFilterAsync(GetCaseByFiltersInputModel filters)
    {
        Expression<Func<CRMCase, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.CaseTypeIds.IsNotNullOrEmpty())
        {
            var caseTypeIdsArray = filters.CaseTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseTypeIdsArray.Contains(p.CRMCaseTypeId));
        }

        if (filters.CaseStatusIds.IsNotNullOrEmpty())
        {
            var caseStatusIdsArray = filters.CaseStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseStatusIdsArray.Contains(p.CRMCaseStatusId));
        }

        if (filters.Search.IsNotNullOrEmpty())
        {
            filter = filter.And(p => p.Description.Contains(filters.Search));
        }

        // Include related entities in the query
        var crmCases = await _caseRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company,CompanyAddress,CompanyContactPerson",
            "Created"
        );

        return crmCases;
    }
    public async Task<PageData<CRMCase>> GetCasesForExportByFilterAsync(CaseCsvExportInputModel filters)   
    {
        Expression<Func<CRMCase, bool>> filter = p => (!p.IsDeleted);

        if (filters.CaseTypeIds.IsNotNullOrEmpty())
        {
            var caseTypeIdsArray = filters.CaseTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseTypeIdsArray.Contains(p.CRMCaseTypeId));
        }

        if (filters.CaseStatusIds.IsNotNullOrEmpty())
        {
            var caseStatusIdsArray = filters.CaseStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseStatusIdsArray.Contains(p.CRMCaseStatusId));
        }

        if (filters.IsActive.IsNotNull())
        {
            filter = filter.And(p => p.IsActive == filters.IsActive);
        }

        // Include related entities in the query
        var crmCases = await _caseRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company",
            "Created"
        );

        return crmCases;
    }

    public async Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase)
    {
        var result = await _caseAssignedToTeamRepository.CreateAsync(assignedToTeam);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.ToEnumString<CrmCaseStatusEnum>());
    }
    public async Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase)
    {
        var result = await _caseAssignedToTeamRepository.UpdateEntityAsync(assignedToTeam);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.ToEnumString<CrmCaseStatusEnum>());
    }

    public async Task<CRMCaseAssignedToTeam?> GetCaseAssignedToTeamAsync(Guid caseId) 
    {
        var data = await _caseAssignedToTeamRepository.GetSingleAsync(x => (x.CRMCaseId == caseId), true);
        return data;
    }

    public async Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase)
    {
        var result = await _caseAssignedToUserRepository.CreateAsync(assignedToUser);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.ToEnumString<CrmCaseStatusEnum>());
    }
    public async Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase)
    {
        var result = await _caseAssignedToUserRepository.UpdateEntityAsync(assignedToUser);
        return result.GetSpStatusSetResponse<CRMCase>(crmCase.CRMCaseStatusId.ToEnumString<CrmCaseStatusEnum>());
    }

    public async Task<CRMCaseAssignedToUser?> GetCaseAssignedToUserAsync(Guid caseId)
    {
        var data = await _caseAssignedToUserRepository.GetSingleAsync(x => (x.CRMCaseId == caseId), true);
        return data;
    }

    //public async Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId)
    //{
    //    return await _mediator.Send(new GetCaseOverviewByIdQuery(caseId));
    //}
    #endregion

}
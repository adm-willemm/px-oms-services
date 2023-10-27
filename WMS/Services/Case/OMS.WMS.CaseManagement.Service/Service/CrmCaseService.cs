
using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class CrmCaseService : ICrmCaseService
{
    private readonly IRepositoryService<CRMCase> _caseRepository;
    private readonly IRepositoryService<CRMCaseAssignedToTeam> _caseAssignedToTeamRepository;
    private readonly IRepositoryService<CRMCaseAssignedToUser> _caseAssignedToUserRepository;
    private readonly IRepositoryService<CRMCaseStatusChange> _caseStatusChangeRepository;

    public CrmCaseService(IRepositoryService<CRMCase> caseRepository, IRepositoryService<CRMCaseAssignedToTeam> caseAssignedToTeamRepository, IRepositoryService<CRMCaseAssignedToUser> caseAssignedToUserRepository, IRepositoryService<CRMCaseStatusChange> caseStatusChangeRepository)
    {
        _caseRepository = caseRepository;
        _caseAssignedToTeamRepository = caseAssignedToTeamRepository;
        _caseAssignedToUserRepository = caseAssignedToUserRepository;
        _caseStatusChangeRepository = caseStatusChangeRepository;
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

    public async Task<CRMCase?> GetCaseAsync(Guid caseId) 
    => await _caseRepository.GetByKeyAsync(
                    filter => filter.IsActive && filter.Id == caseId);


    public async Task<CRMCase?> GetCaseByIdAsync(Guid caseId) 
        => await _caseRepository.GetByKeyAsync(
                        filter => filter.IsActive && filter.Id == caseId,
                        includeFunc: query => query.Include(e => e.CRMCaseProblemType)
                                                .Include(e => e.CRMCasePriority)
                                                .Include(e => e.CRMCaseCategory)
                                                .Include(e => e.CRMCaseRequestType)
                                                .Include(e => e.CRMCaseType)
                                                .Include(e => e.CRMCaseResolutionType)
                                                .Include(e => e.CRMCaseServiceType)
                                                .Include(e => e.CRMCaseProblemReason)
                                                .Include(e => e.CRMCaseStatus)
                                                .Include(e => e.Company)
                                                .Include(e => e.CompanyAddress)
                                                .Include(e => e.CompanyContactPerson));

    public async Task<PageData<CRMCase>> GetCasesByFilterAsync(GetCaseByFiltersInputModel filters)
    {
        Expression<Func<CRMCase, bool>> filter = e => e.IsActive;

        var typeIds = filters.CaseTypeIds.Split(',').Select(int.Parse);
        filter = string.IsNullOrEmpty(filters.CaseTypeIds) ? filter : filter.And(p => typeIds.Contains(p.CRMCaseTypeId));
        var statusIds = filters.CaseStatusIds.Split(',').Select(int.Parse);
        filter = string.IsNullOrEmpty(filters.CaseStatusIds) ? filter : filter.And(p => statusIds.Contains(p.CRMCaseStatusId));
        filter = string.IsNullOrEmpty(filters.Search) ? filter : filter.And(p => p.Description.Contains(filters.Search));

        return await _caseRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.CRMCaseProblemType)
                                                    .Include(e => e.CRMCasePriority)
                                                    .Include(e => e.CRMCaseCategory)
                                                    .Include(e => e.CRMCaseRequestType)
                                                    .Include(e => e.CRMCaseType)
                                                    .Include(e => e.CRMCaseResolutionType)
                                                    .Include(e => e.CRMCaseServiceType)
                                                    .Include(e => e.CRMCaseProblemReason)
                                                    .Include(e => e.CRMCaseStatus)
                                                    .Include(e => e.Company)
                                                    .Include(e => e.CompanyAddress)
                                                    .Include(e => e.CompanyContactPerson),
                            orderBy: "Created");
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
        return await _caseRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.CRMCaseProblemType)
                                                    .Include(e => e.CRMCasePriority)
                                                    .Include(e => e.CRMCaseCategory)
                                                    .Include(e => e.CRMCaseRequestType)
                                                    .Include(e => e.CRMCaseType)
                                                    .Include(e => e.CRMCaseResolutionType)
                                                    .Include(e => e.CRMCaseServiceType)
                                                    .Include(e => e.CRMCaseProblemReason)
                                                    .Include(e => e.CRMCaseStatus)
                                                    .Include(e => e.Company),
                            orderBy: "Created");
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

    public async Task<SpResponse> AddCaseStatusChangeAsync(CRMCaseStatusChange statusChange) 
    {
        var result = await _caseStatusChangeRepository.CreateAsync(statusChange);
        return result.GetSpCreateResponse<CRMCaseStatusChange>();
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
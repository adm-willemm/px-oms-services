using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using System.Linq.Expressions;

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
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company"
        );
        return crmCase;
    }

    public async Task<IEnumerable<CRMCase>> GetCasesByFilterAsync(GetCaseByFiltersInputModel filters) 
    {
        Expression<Func<CRMCase, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.CaseTypeIds))
        {
            var caseTypeIdsArray = filters.CaseTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseTypeIdsArray.Contains(p.CRMCaseTypeId));
        }

        if (!string.IsNullOrWhiteSpace(filters.CaseStatusIds))
        {
            var caseStatusIdsArray = filters.CaseStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => caseStatusIdsArray.Contains(p.CRMCaseStatusId)); 
        }

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            filter = filter.And(p => p.Description.Contains(filters.Search));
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

    public async Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam)  
    {
        var result = await _caseAssignedToTeamRepository.CreateAsync(assignedToTeam);
        return result.GetSpCreateResponse<CRMCaseAssignedToTeam>();
    }    
    public async Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam) 
    {
        var result = await _caseAssignedToTeamRepository.UpdateEntityAsync(assignedToTeam);
        return result.GetSpDeleteResponse<CRMCaseAssignedToTeam>();
    }

    public async Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser)
    {
        var result = await _caseAssignedToUserRepository.CreateAsync(assignedToUser);
        return result.GetSpCreateResponse<CRMCaseAssignedToUser>();
    }
    public async Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser)
    {
        var result = await _caseAssignedToUserRepository.UpdateEntityAsync(assignedToUser);
        return result.GetSpDeleteResponse<CRMCaseAssignedToUser>();
    }

    //public async Task<OMSResponse> GetCasesByFilterAsync(GetCaseByFiltersInputModel model)
    //{
    //    return await _mediator.Send(new GetCasesFilterQuery(model));
    //}

    //public async Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId)
    //{
    //    return await _mediator.Send(new GetCaseOverviewByIdQuery(caseId));
    //}
    #endregion



    //#region Case
    //public async Task<OMSResponse> GetCasesByFilterAsync(GetCaseByFiltersInputModel model)
    //{
    //    return await _mediator.Send(new GetCasesFilterQuery(model));
    //}
    //public async Task<OMSResponse> GetCaseByIdAsync(string caseId)
    //{
    //    return await _mediator.Send(new GetCaseByIdQuery(caseId));
    //}

    //public async Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId)
    //{
    //    return await _mediator.Send(new GetCaseOverviewByIdQuery(caseId));
    //}
    //#endregion

    //#region Case Note
    //public async Task<OMSResponse> AddCaseNoteAsync(AddCaseNoteInputModel model)
    //{
    //    return await _mediator.Send(new AddCaseNoteCommand(model));
    //}
    //public async Task<OMSResponse> UpdateCaseNoteAsync(UpdateCaseNoteInputModel model)
    //{
    //    return await _mediator.Send(new UpdateCaseNoteCommand(model));
    //}
    //public async Task<OMSResponse> DeleteCaseNoteAsync(DeleteCaseNoteInputModel model)
    //{
    //    return await _mediator.Send(new DeleteCaseNoteCommand(model));
    //}
    //public async Task<OMSResponse> GetCaseNoteByIdAsync(Guid Id)
    //{
    //    return await _mediator.Send(new GetCaseNoteByIdQuery(Id));
    //}
    //public async Task<OMSResponse> GetCaseNotesByCaseIdAsync(Guid caseId)
    //{
    //    return await _mediator.Send(new GetCaseNotesByCaseIdQuery(caseId));
    //}
    //#endregion

    //public async Task<OMSResponse> AssignCaseAsync(AssignCaseInputModel model)
    //{
    //    return await _mediator.Send(new AssignCaseCommand(model));
    //}
}
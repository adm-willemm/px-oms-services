namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmCaseService
{
    Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam);
    Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser);
    #region Case
    Task<SpResponse> CreateCaseAsync(CRMCase crmCase);
    Task<SpResponse> DeleteCaseAsync(CRMCase crmCase);
    Task<CRMCase?> GetCaseByIdAsync(Guid caseId);
    Task<IEnumerable<CRMCase>> GetCasesByFilterAsync(GetCaseByFiltersInputModel filters);
    Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam);
    Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser);
    Task<SpResponse> UpdateCaseAsync(CRMCase crmCase);
    #endregion
}

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmCaseService
{
    #region Case
    Task<SpResponse> CreateCaseAsync(CRMCase crmCase);
    Task<SpResponse> DeleteCaseAsync(CRMCase crmCase);
    Task<CRMCase?> GetCaseByIdAsync(Guid caseId);
    Task<IEnumerable<CRMCase>> GetCasesByFilterAsync(GetCaseByFiltersInputModel filters);
    Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase);
    Task<CRMCaseAssignedToTeam?> GetCaseAssignedToTeamAsync(Guid caseId);
    Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase);
    Task<CRMCaseAssignedToUser?> GetCaseAssignedToUserAsync(Guid caseId);
    Task<SpResponse> UpdateCaseAsync(CRMCase crmCase);
    Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase);
    Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase);
    Task<IEnumerable<CRMCase>> GetCasesForExportByFilterAsync(CaseCsvExportInputModel filters);

    #endregion

}

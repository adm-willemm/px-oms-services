using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICRMCaseService
{
    #region Case
    Task<SpResponse> CreateCaseAsync(CRMCase crmCase);

    Task<CRMCase> CreateCase(CRMCase crmCase);
    Task<SpResponse> DeleteCaseAsync(CRMCase crmCase);
    Task<CRMCase?> GetCaseByIdAsync(Guid caseId);

    Task<PageData<CRMCase>> GetCasesByFilterAsync(PaginationModel pagination, Filters.GetCRMCasesFilter filters, CancellationToken token = default);
    Task<SpResponse> UpdateCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase);
    Task<CRMCaseAssignedToTeam?> GetCaseAssignedToTeamAsync(Guid caseId);
    Task<SpResponse> UpdateCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase);
    Task<CRMCaseAssignedToUser?> GetCaseAssignedToUserAsync(Guid caseId);
    Task<SpResponse> UpdateCaseAsync(CRMCase crmCase);
    Task<SpResponse> AddCaseAssignedToTeamAsync(CRMCaseAssignedToTeam assignedToTeam, CRMCase crmCase);
    Task<SpResponse> AddCaseAssignedToUserAsync(CRMCaseAssignedToUser assignedToUser, CRMCase crmCase);
    Task<PageData<CRMCase>> GetCasesForExportByFilterAsync(CaseCsvExportInputModel filters);
    Task<SpResponse> AddCaseStatusChangeAsync(CRMCaseStatusChange statusChange);
    Task<CRMCase?> GetCaseAsync(Guid caseId);

    #endregion

}

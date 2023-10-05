namespace BuildingBlocks.Domain.Constants;

/// <summary>
/// Contains all the Queries going down to the UI-Module when initialised
/// NB! Cases from CRM are in fact defined within WMS as Job-Cards
///     overview:
///         1.  List of Retailers appearing on Cases or Available for Case work
///         2.  List CRM Cases Grouped by Status/Type
///         3.  List of Users Handling or Approving Case work
///         4.  List of Warehouses comprised within the WMS
///         5.  Intermittently supply Lists of Selected Case Details, by Selection in the UI
///         6.  
/// </summary>
public static class CaseQueryConstants
{
    public const string GetAllCrmCaseType = "[crm].[CRMCaseType_GetAll]";
    public const string GetAllCrmCaseSource = "[crm].[CRMCaseSource_GetAll]";
    public const string GetAllCrmCaseSolutionType = "[crm].[CRMCaseSolutionType_GetAll]";
    public const string GetAllCrmCaseProblemType = "[crm].[CRMCaseProblemType_GetAll]";
    public const string GetAllCrmCaseArea = "[crm].[CRMCaseArea_GetAll]";
    public const string GetAllCrmCasePriority = "[crm].[CRMCasePriority_GetAll]";

    #region CrmCase SP
    public const string CreateCRMCase = "[crm].[CRMCase_Create]";
    public const string DeleteCase = "[crm].[CRMCase_Delete]";
    public const string UpdateCRMCase = "[crm].[CRMCase_Update]";
    public const string GetCrmCaseByFilters = "[crm].[CRMCase_GetByFilters]";
    public const string GetCrmCaseById = "[crm].[CRMCase_GetById]";
    public const string AssignCase = "[crm].[CRMCaseAssignedToUser_Assign]";
    public const string GetCrmCaseOverviewById = "[crm].[CRMCase_GetOverview]";
    public const string GetCrmCaseReferenceNo = "SELECT [crm].[GetNextReferenceNo]()"; 
    #endregion

    #region CrmCaseNote SP
    public const string AddCaseNote = "[crm].[CRMCaseNote_Add]";
    public const string UpdateCaseNote = "[crm].[CRMCaseNote_Update]";
    public const string DeleteCaseNote = "[crm].[CRMCaseNote_Delete]";
    public const string GetCaseNoteById = "[crm].[CRMCaseNote_GetById]";
    public const string GetCaseNotesByCaseId = "[crm].[CRMCaseNote_GetByCaseId]";
    #endregion

    #region CrmTeam SP
    public const string GetAllCrmTeam = "[crm].[CRMTeam_GetAll]";
    public const string GetAllCrmTeamMembersByTeamId = "[crm].[CRMTeamMember_GetByCrmTeamId]";
    public const string GetAllCrmPersonsByFilters = "[crm].[Person_GetAllByFilters]";
    public const string GetCrmTeamByRegionId = "[crm].[CRMTeam_GetByRegionId]";
    #endregion

    #region CrmPerson SP
    public const string GetAllCrmUsersByCompanyId = "[crm].[Person_GetAllByCompanyId]";
    #endregion
}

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
    public const string GetAllCrmServiceTypes = "[crm].[CRMServiceType_GetAll]"; 
    public const string GetAllCrmServiceCaseTypes = "[crm].[CRMServiceCaseType_GetAll]";
    public const string GetAllCrmServiceCaseItems = "[crm].[CRMServiceCaseItem_GetAll]"; 
    public const string GetAllCrmRequestTypes = "[crm].[CRMRequestType_GetAll]";
    public const string GetAllCrmCaseCategories = "[crm].[CRMCaseCategory_GetAll]";
    public const string GetAllCrmCaseStatuses = "[crm].[CRMCaseStatus_GetAll]";

    #region CrmCase SP
    public const string CreateCRMCaseDetails = "[crm].[CRMCase_CreateDetails]";
    public const string DeleteCase = "[crm].[CRMCase_Delete]"; 
    public const string UpdateCRMCaseDetails = "[crm].[CRMCase_UpdateDetails]";
    public const string GetCrmCaseByFilters = "[crm].[CRMCase_GetByFilters]";
    public const string GetCrmCaseById = "[crm].[CRMCase_GetById]";
    public const string AssignCase = "[crm].[CRMCaseAssignedToUser_Assign]";
    public const string GetCrmCaseOverviewById = "[crm].[CRMCase_GetOverview]";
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

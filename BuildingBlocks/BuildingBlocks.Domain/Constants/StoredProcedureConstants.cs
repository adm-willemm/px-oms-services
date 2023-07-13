namespace BuildingBlocks.Domain.Constants;

public static class StoredProcedureConstants
{
    public const string GetAllCrmServiceTypes = "[crm].[CRMServiceType_GetAll]"; 
    public const string GetCrmCaseByFilters = "[crm.CRMCase_GetByFilters]";
    public const string GetCrmCaseById = "[crm.CRMCase_GetById]"; 
}

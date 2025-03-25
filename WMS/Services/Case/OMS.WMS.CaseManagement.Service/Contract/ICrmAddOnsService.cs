namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmAddonsService
{
    Task<IEnumerable<CRMCaseCategory>> GetAllCaseCategoriesAsync();
    Task<IEnumerable<CRMCasePriority>> GetAllCasePrioritiesAsync();
    Task<IEnumerable<CRMCaseProblemReason>> GetAllCaseProblemReasonsAsync();
    Task<IEnumerable<CRMCaseProblemType>> GetAllCaseProblemTypesAsync();
    Task<IEnumerable<CRMCaseRequestType>> GetAllCaseRequestTypesAsync();
    Task<IEnumerable<CRMCaseResolutionType>> GetAllCaseResolutionTypesAsync();
    Task<IEnumerable<CRMCaseServiceType>> GetAllCaseServiceTypesAsync();
    Task<IEnumerable<CRMCaseType>> GetAllCaseTypesAsync();
    Task<IEnumerable<JobCardType>> GetAllJobCardTypesAsync();

    Task<IEnumerable<CRMCaseStatus>> GetAllCaseStatusesAsync();
    Task<IEnumerable<JobCardStatus>> GetAllJobCardStatusAsync();
}

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICaseManagementService
{
    Task<OMSResponse> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model);
    Task<CrmOutputPaginatedData> GetCasesByFilterAsync(GetCaseByFiltersInputModel model);
    Task<OMSResponse> GetCaseByIdAsync(string caseId);
    Task<OMSResponse> UpdateCaseDetailsAsync(UpdateCaseDetailsInputModel model);
}

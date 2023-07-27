namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICaseManagementService
{
    Task<OMSResponse> CreateCaseDetailsAsync(CreateCaseDetailsInputModel model);
    Task<OMSResponse> AddCaseNoteAsync(AddCaseNoteInputModel model); 
    Task<OMSResponse> GetCasesByFilterAsync(GetCaseByFiltersInputModel model);
    Task<OMSResponse> GetCaseByIdAsync(string caseId);
    Task<OMSResponse> UpdateCaseDetailsAsync(UpdateCaseDetailsInputModel model);
    Task<OMSResponse> AssignCaseAsync(AssignCaseInputModel model); 
    Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId); 
}
 
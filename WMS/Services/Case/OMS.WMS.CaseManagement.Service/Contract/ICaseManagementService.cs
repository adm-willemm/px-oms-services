namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICaseManagementService
{
    #region Case
    Task<OMSResponse> CreateCaseAsync(CreateCaseInputModel model);
    Task<OMSResponse> UpdateCaseAsync(UpdateCaseInputModel model); 
    Task<OMSResponse> DeleteCaseAsync(DeleteCaseInputModel model);
    Task<OMSResponse> GetCasesByFilterAsync(GetCaseByFiltersInputModel model);
    Task<OMSResponse> GetCaseByIdAsync(string caseId);
    Task<OMSResponse> GetCaseOverviewByIdAsync(Guid caseId);
    Task<OMSResponse> AssignCaseAsync(AssignCaseInputModel model);

    #endregion

    #region Case Note
    Task<OMSResponse> AddCaseNoteAsync(AddCaseNoteInputModel model);
    Task<OMSResponse> UpdateCaseNoteAsync(UpdateCaseNoteInputModel model);
    Task<OMSResponse> GetCaseNoteByIdAsync(Guid Id);  
    Task<OMSResponse> GetCaseNotesByCaseIdAsync(Guid caseId);   
    Task<OMSResponse> DeleteCaseNoteAsync(DeleteCaseNoteInputModel model); 
    #endregion

}
 
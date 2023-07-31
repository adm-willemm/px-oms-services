namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmAddOnsService
{
    Task<OMSResponse> GetAllServiceTypesAsync();
    Task<OMSResponse> GetAllRequestTypesAsync(int? serviceTypeId);
    Task<OMSResponse> GetAllCaseCategoriesAsync(int? requestTypeId);
    Task<OMSResponse> GetAllCaseStatusesAsync();
    Task<OMSResponse> GetAllServiceCaseTypesAsync(); 
    Task<OMSResponse> GetAllServiceCaseItemsAsync(int? caseCategoryId);   
}

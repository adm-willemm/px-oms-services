namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmAddOnsService
{
    Task<OMSResponse> GetAllServiceTypesAsync();
    Task<OMSResponse> GetAllRequestTypesAsync();
    Task<OMSResponse> GetAllCaseCategoriesAsync();
    Task<OMSResponse> GetAllCaseStatusesAsync();
}

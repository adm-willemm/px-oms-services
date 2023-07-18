using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICrmAddOnsService
{
    Task<OMSResponse> GetAllServiceTypesAsync();
    Task<OMSResponse> GetAllRequestTypesAsync();
    Task<OMSResponse> GetAllCaseCategoriesAsync();
    Task<OMSResponse> GetAllCaseStatusesAsync();
}

using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICrmAddOnsService  
{
    Task<List<CrmServiceTypesOutputModel>> GetAllServiceTypesAsync(); 
}
 
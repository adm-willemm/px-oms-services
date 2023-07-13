namespace OMS.WMS.CaseManagement.Api.Interface;

public interface ICrmAddOnsService
{
    Task<List<CrmServiceTypesOutputModel>> GetAllServiceTypesAsync();
    Task<List<CrmRequestTypesOutputModel>> GetAllRequestTypesAsync();
}

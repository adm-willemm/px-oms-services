using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface ICrmPersonService
{
    Task<OMSResponse> GetAllCrmPersonsByFilterAsync(GetCrmPersonsByFiltersInputModel model);
}

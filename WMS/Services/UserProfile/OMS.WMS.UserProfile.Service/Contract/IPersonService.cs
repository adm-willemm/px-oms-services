using OMS.WMS.UserProfile.Service.Models.Input;

namespace OMS.WMS.UserProfile.Service.Contract;

public interface IPersonService
{
    Task<PageData<Person>> GetAllCrmPersonsByFilterAsync(GetPersonsByFiltersInputModel filters);
    Task<Person?> GetPersonByIdAsync(Guid personId);
}

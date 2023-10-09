using OMS.WMS.UserProfile.Service.Models.Input;

namespace OMS.WMS.UserProfile.Service.Contract;

public interface IPersonService
{
    Task<IEnumerable<Person>> GetAllCrmPersonsByFilterAsync(GetPersonsByFiltersInputModel filters);
    Task<Person?> GetPersonByIdAsync(Guid personId);
}

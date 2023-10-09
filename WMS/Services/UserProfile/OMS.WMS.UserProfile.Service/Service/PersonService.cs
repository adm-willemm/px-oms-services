using OMS.WMS.UserProfile.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.UserProfile.Service.Service;

public sealed class PersonService : IPersonService
{
    private readonly IRepositoryService<Person> _personRepository;

    public PersonService(IRepositoryService<Person> personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<Person?> GetPersonByIdAsync(Guid personId) 
    {
        Expression<Func<Person, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.Id == personId);

        // Include related entities in the query
        var crmCase = await _personRepository.GetByIdAsync(
            filter,
            includeProperties: "Gender,Title,Designation,UserProfile,Company"
        );
        return crmCase;
    }

    public async Task<IEnumerable<Person>> GetAllCrmPersonsByFilterAsync(GetPersonsByFiltersInputModel filters)
    {
        Expression<Func<Person, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        //filter = filter.And(p => p.CompanyId == filters.CompanyId);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            filter = filter.And(p => p.FirstName.Contains(filters.Search) || p.Surname.Contains(filters.Search));
        }

        // Include related entities in the query
        var persons = await _personRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "Gender,Title,Designation,UserProfile,Company",
            "Created"
        );

        return persons;
    }

}
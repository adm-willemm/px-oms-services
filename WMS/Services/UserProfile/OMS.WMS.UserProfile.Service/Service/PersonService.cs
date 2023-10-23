using Microsoft.EntityFrameworkCore;
using OMS.WMS.UserProfile.Service.Models.Input;
using System.Drawing.Printing;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.UserProfile.Service.Service;

public sealed class PersonService : IPersonService
{
    private readonly IRepositoryService<Person> _personRepository;

    public PersonService(IRepositoryService<Person> personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<Person?> GetPersonByIdAsync(Guid personId) 
        => await _personRepository.GetByKeyAsync(
                        filter: filter => filter.IsActive && filter.Id == personId,
                        includeFunc: query => query.Include(e => e.Gender)
                                                .Include(e => e.Title)
                                                .Include(e => e.Designation)
                                                .Include(e => e.UserProfile)
                                                .Include(e => e.Company));

    public async Task<PageData<Person>> GetAllCrmPersonsByFilterAsync(GetPersonsByFiltersInputModel filters) 
        => await _personRepository.GetAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter => string.IsNullOrWhiteSpace(filters.Search) ? filter.IsActive : filter.IsActive && (filter.FirstName.Contains(filters.Search) || filter.Surname.Contains(filters.Search)),
                            includeFunc: query => query.Include(e => e.Gender)
                                                    .Include(e => e.Title)
                                                    .Include(e => e.Designation)
                                                    .Include(e => e.UserProfile)
                                                    .Include(e => e.Company),
                            orderBy: ordered => ordered.Created);

}
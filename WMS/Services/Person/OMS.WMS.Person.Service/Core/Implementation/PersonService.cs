using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Person.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using System.Linq.Expressions;
using MongoDB.Driver.Core.Operations;
using System.Threading;
using System.Collections.Generic;
using OMS.WMS.Person.Data.Filters;
//using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Person.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Models.Response;
using System.Linq;
using BuildingBlocks.Infrastructure.ExtensionsManager;

public class PersonService : IPersonService
{
    private readonly OMSWMSDbContext _context;

    private readonly IRepositoryService<Person> _repositoryService;
    private readonly IRepositoryService<Designation> _designationService;
    private readonly IRepositoryService<Title>  _titleService;
    private readonly IRepositoryService<Gender> _genderService; 
    private readonly IRepositoryService<CompanyPerson> _companyPersonService;
    private readonly IRepositoryService<Company> _companyService;

    public PersonService(
            OMSWMSDbContext context,
            IRepositoryService<Person> repositoryService, IRepositoryService<Designation> designationService, 
            IRepositoryService<Title> titleService, IRepositoryService<Gender> genderService,
            IRepositoryService<CompanyPerson> companyPersonService,
            IRepositoryService<Company> companyService)
    {
        _context = context;
        _repositoryService = repositoryService;
        _designationService = designationService;
        _titleService = titleService;
        _genderService = genderService;
        _companyPersonService = companyPersonService;
        _companyService = companyService;
    }

    private static Expression<Func<Person, bool>> BuildFilterParams(GetPersonsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Person, bool>> predicate = e => true;

        if (filter.PersonId.HasValue && filter.PersonId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.PersonId.Value);            
        }

        if (!string.IsNullOrEmpty(filter.FirstName))
        {
            predicate = predicate.And(e => e.FirstName.Contains(filter.FirstName));
        }
        if (!string.IsNullOrEmpty(filter.Surname))
        {
            predicate = predicate.And(e => e.Surname.Contains(filter.Surname));
        }
        if (!string.IsNullOrEmpty(filter.EmployeeNumber))
        {
            predicate = predicate.And(e => e.EmployeeNumber.Contains(filter.EmployeeNumber));
        }
        if (!string.IsNullOrEmpty(filter.IDNumber))
        {
            predicate = predicate.And(e => e.IDNumber.Contains(filter.IDNumber));
        }        
        if (!string.IsNullOrEmpty(filter.Company))
        {
            predicate = predicate.And(e => e.CompanyPeople != null && e.CompanyPeople.Any(cp => cp.Company.CompanyName.Contains(filter.Company)));
        }

        return predicate;
    }

    public async Task<Person> GetPersonById(Guid id)
     => await _repositoryService.GetByKeyAsync(filter: e => e.Id == id);

    public async Task<Person> CreatePerson(Person person)
    {
        if (person == null)
            throw new ArgumentNullException(nameof(person));

        person.Id = Guid.NewGuid();
        person.IsActive = true;

        await _context.AddAsync(person);
        await _context.SaveChangesAsync();

        return person;
    }

    public async Task<PageData<Person>> GetAllPersons(PaginationModel Pagination, GetPersonsFilter filter, CancellationToken token = default)
    {
        Expression<Func<Person, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.ExtendPersonIncludes(),
                                Pagination.SortBy, token);
    }

    public async Task<bool> UpdatePerson(Person person)
    {
        if (person == null)
            throw new ArgumentNullException(nameof(person));

        _context.Update(person);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<Designation>> GetDesignations()
    => await _designationService.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<Title>> GetTitles()
        => await _titleService.GetAsync(filter: C => C.IsActive);

    public async Task<IEnumerable<Gender>> GetGenders()
        => await _genderService.GetAsync(filter: g => g.IsActive);

    public async Task<IEnumerable<Person>> GetPersonsByCompany(Guid companyId)
    {        
        List<Person> people = await _repositoryService.GetAsync(filter: e => e.IsActive, includeFunc: e => e.Include(x => x.CompanyPeople));
        people = people
                .Where(s => s.CompanyPeople.Any(a => a.CompanyId == companyId)).ToList();
                                    
        return people;        

    }

    public async Task<IEnumerable<Person>> GetPersonsByCompanyContact(Guid companyId)
    {
        List<CompanyPerson> companyPeople = await _companyPersonService.GetAsync(filter: e => e.IsCompanyContact.Value, includeFunc: e => e.Include(x => x.Person));
        return companyPeople.Select(e => e.Person).ToList();        
    }
}
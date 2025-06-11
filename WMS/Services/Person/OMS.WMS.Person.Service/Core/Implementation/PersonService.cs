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
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Person.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Models.Response;
using System.Linq;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using System.Data.Common;
using System.Data;
using Microsoft.Data.SqlClient;

public class PersonService : IPersonService
{
    private readonly OMSWMSDbContext _context;

    private readonly IRepositoryService<Person> _repositoryService;
    private readonly IRepositoryService<Designation> _designationService;
    private readonly IRepositoryService<Title>  _titleService;
    private readonly IRepositoryService<Gender> _genderService;     
    private readonly IRepositoryService<Company> _companyService;
    private readonly IRepositoryService<ContactType> _contactTypeService;
    private readonly IRepositoryService<ContactDetail> _contactDetailService;
    private readonly IRepositoryService<ContactDetailType> _contactDetailTypeService;
    private readonly IRepositoryService<PersonAudit> _personAuditService;
    private readonly IRepositoryService<ContactDetailAudit> _contactDetailAuditService;
    public PersonService(
            OMSWMSDbContext context,
            IRepositoryService<Person> repositoryService, IRepositoryService<Designation> designationService, 
            IRepositoryService<Title> titleService, IRepositoryService<Gender> genderService,            
            IRepositoryService<Company> companyService,
            IRepositoryService<ContactType> contactTypeService,
            IRepositoryService<ContactDetail> contactDetailService,
            IRepositoryService<ContactDetailType> contactDetailTypeService,
            IRepositoryService<PersonAudit> personAuditService,
            IRepositoryService<ContactDetailAudit> contactDetailAuditService)
    {
        _context = context;
        _repositoryService = repositoryService;
        _designationService = designationService;
        _titleService = titleService;
        _genderService = genderService;       
        _companyService = companyService;
        _contactTypeService = contactTypeService;
        _contactDetailService = contactDetailService;
        _contactDetailTypeService = contactDetailTypeService;
        _personAuditService = personAuditService;
        _contactDetailAuditService = contactDetailAuditService;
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

        if (filter.PersonIds.Length > 0 && filter.PersonIds.All(e => !e.Equals(Guid.Empty)))
        {
            predicate = predicate.And(e => filter.PersonIds.Contains(e.Id));
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
            predicate = predicate.And(e => e.Companies.Any(a => a.Id == filter.CompanyId.Value));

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
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Companies.Any(cp => cp.CompanyName.Contains(filter.CompanyName)));
        }

        if (!string.IsNullOrEmpty(filter.OtherName))
        {
            predicate = predicate.And(e => e.OtherName.Contains(filter.OtherName));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue && filter.IsDeleted.Value != null)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }


        if (!string.IsNullOrEmpty(filter.PassportNumber))
        {
            predicate = predicate.And(e => e.PassportNumber.Contains(filter.PassportNumber));
        }

        if (!string.IsNullOrEmpty(filter.Department))
        {
            predicate = predicate.And(e => e.Department.Contains(filter.Department));
        }


        if (filter.DesignationId.HasValue && filter.DesignationId.Value > 0)
        {
            predicate = predicate.And(e => e.DesignationId == filter.DesignationId.Value);
        }

        if (filter.GenderId.HasValue && filter.GenderId.Value > 0)
        {
            predicate = predicate.And(e => e.GenderId == filter.GenderId.Value);
        }

        if (filter.TitleId.HasValue && filter.TitleId.Value > 0)
        {
            predicate = predicate.And(e => e.TitleId == filter.TitleId.Value);
        }

        if (filter.DateOfBirth != null)
        {
            predicate = predicate.And(e => e.DOB >= filter.DateOfBirth & e.DOB <= filter.DateOfBirth);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.FirstName.Contains(filter.TryMatch) || e.Surname.Contains(filter.TryMatch) || e.OtherName.Contains(filter.TryMatch));
        }

        if (filter.IsDriver.HasValue && filter.IsDriver.Value != null)
        {
            predicate = predicate.And(e => e.IsDriver == filter.IsDriver.Value);
        }

        if (!string.IsNullOrEmpty(filter.LicenceCode))
        {
            predicate = predicate.And(e => e.LicenceCode.Contains(filter.LicenceCode));
        }

        if (!string.IsNullOrEmpty(filter.LicenceNo))
        {
            predicate = predicate.And(e => e.LicenceNo.Contains(filter.LicenceNo));
        }

        if (filter.LicenceStatus.HasValue && filter.LicenceStatus.Value != null)
        {
            predicate = predicate.And(e => e.LicenceStatus == filter.LicenceStatus.Value);
        }

        if (filter.DriversLicenceIssueDate != null)
        {
            predicate = predicate.And(e => e.LicenceIssueDate >= filter.DriversLicenceIssueDate & e.LicenceIssueDate <= filter.DriversLicenceIssueDate);
        }

        return predicate;
    }

    private static Expression<Func<ContactDetail, bool>> BuildFilterParams(GetContactsDetailsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<ContactDetail, bool>> predicate = e => true;

        if (filter.PersonId.HasValue && filter.PersonId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.PersonId == filter.PersonId.Value);
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
            predicate = predicate.And(e => e.Company.Id == filter.CompanyId.Value);

        if (!string.IsNullOrEmpty(filter.FirstName))
        {
            predicate = predicate.And(e => e.Person.FirstName.Contains(filter.FirstName));
        }
        if (!string.IsNullOrEmpty(filter.Surname))
        {
            predicate = predicate.And(e => e.Person.Surname.Contains(filter.Surname));
        }
        if (!string.IsNullOrEmpty(filter.EmployeeNumber))
        {
            predicate = predicate.And(e => e.Person.EmployeeNumber.Contains(filter.EmployeeNumber));
        }
        if (!string.IsNullOrEmpty(filter.IDNumber))
        {
            predicate = predicate.And(e => e.Person.IDNumber.Contains(filter.IDNumber));
        }
        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (!string.IsNullOrEmpty(filter.OtherName))
        {
            predicate = predicate.And(e => e.Person.OtherName.Contains(filter.OtherName));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue && filter.IsDeleted.Value != null)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (!string.IsNullOrEmpty(filter.ContactValue))
        {
            predicate = predicate.And(e => e.ContactValue.Contains(filter.ContactValue));
        }

        if (filter.ContactDetailTypeId.HasValue && filter.ContactDetailTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.ContactDetailTypeId == filter.ContactDetailTypeId.Value);
        }

        if (filter.ContactTypeId.HasValue && filter.ContactTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.ContactTypeId == filter.ContactTypeId.Value);
        }


        if (!string.IsNullOrEmpty(filter.PassportNumber))
        {
            predicate = predicate.And(e => e.Person.PassportNumber.Contains(filter.PassportNumber));
        }

        if (!string.IsNullOrEmpty(filter.Department))
        {
            predicate = predicate.And(e => e.Person.Department.Contains(filter.Department));
        }

        if (filter.GenderId.HasValue && filter.GenderId.Value > 0)
        {
            predicate = predicate.And(e => e.Person.GenderId == filter.GenderId.Value);
        }

        if (filter.TitleId.HasValue && filter.TitleId.Value > 0)
        {
            predicate = predicate.And(e => e.Person.TitleId == filter.TitleId.Value);
        }

        if (filter.DateOfBirth != null)
        {
            predicate = predicate.And(e => e.Person.DOB >= filter.DateOfBirth & e.Person.DOB <= filter.DateOfBirth);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.Person.FirstName.Contains(filter.TryMatch) || e.Person.Surname.Contains(filter.TryMatch) || e.Person.OtherName.Contains(filter.TryMatch));
        }

        if (filter.IsPrimary.HasValue && filter.IsPrimary.Value != null)
        {
            predicate = predicate.And(e => e.IsPrimary == filter.IsPrimary.Value);
        }

        return predicate;
    }

    public async Task<Person> GetPersonById(Guid id)
     => await _repositoryService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: a => a.Include(x => x.Title).Include(x => x.Designation).Include(x => x.Gender));

    public async Task<Person> CreatePerson(Person person)
    {
        if (person.mig_pers_id == null || !person.mig_pers_id.HasValue || person.mig_pers_id <= 0)
        {
            int? migId = _context.People.Max(x => x.mig_pers_id);

            if (migId.HasValue)
                person.mig_pers_id = migId.Value + 1;
        }

        if (person == null)
            throw new ArgumentNullException(nameof(person));

        person.Id = Guid.NewGuid();
        person.IsActive = true;
        person.Created = DateTimeOffset.Now;
        person.Modified = DateTimeOffset.Now;

        if (person.IsDriver)
        {
            //Validate ID Number is unique
            if (person.IDNumber != null)
            {
                var driver = _context.People.AsNoTracking().Where(c => c.IDNumber == person.IDNumber && c.IsDriver == true && c.IsDeleted == false && c.IsActive == true).FirstOrDefault();
                if (driver != null)
                {
                    throw new Exception("Driver with ID number already exist");
                }
            }

            //Validate Licence Number is unique
            if (person.LicenceNo != null)
            {
                var driver = _context.People.AsNoTracking().Where(c => c.LicenceNo == person.LicenceNo && c.IsDriver == true && c.IsDeleted == false && c.IsActive == true).FirstOrDefault();
                if (driver != null)
                {
                    throw new Exception("Driver Licence Number already exist");
                }
            }
        }

        await _context.AddAsync(person);

        // Add Initial Person Audit or History Record
        var personAudit = person.Adapt<PersonAudit>();
        personAudit.HistoryId = Guid.NewGuid();
        personAudit.VersionId = 1;
        _context.PersonAudits.Add(personAudit);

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

    public async Task<PageData<ContactDetail>> GetAllContactsDetails(PaginationModel Pagination, GetContactsDetailsFilter filter, CancellationToken token = default)
    {
        Expression<Func<ContactDetail, bool>> query_filter = BuildFilterParams(filter);
        return await _contactDetailService.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.ExtendContactDetailIncludes(),
                                Pagination.SortBy, token);
    }

    public async Task<PageData<Person>> GetAllContactsDetailsPersons(PaginationModel Pagination, GetContactsDetailsFilter filter, CancellationToken token = default)
    {
        Expression<Func<ContactDetail, bool>> query_filter = BuildFilterParams(filter);
        var result = await _contactDetailService.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.ExtendContactDetailIncludes(),
                                Pagination.SortBy, token);

        var contactPersons = result.EntityData.Select(c => c.Person).ToList();
        if (contactPersons.Any())
        {
            contactPersons = contactPersons.Where(param => param != null).ToList();
            var newFilter = new GetPersonsFilter();
            newFilter.PersonIds = contactPersons.Select(c => c.Id).ToArray();

          return await this.GetAllPersons(Pagination, newFilter, token);
        }

        return new PageData<Person>();
    }


    public async Task<bool> UpdatePerson(Person person)
    {
        if (person == null)
            throw new ArgumentNullException(nameof(person));

        person.Modified = DateTimeOffset.Now;


        if (person.IsDriver)
        {
            //Validate ID Number is unique
            if (person.IDNumber != null)
            {
                var driver = _context.People.AsNoTracking().Where(c => c.IDNumber == person.IDNumber && c.IsDriver == true && c.IsDeleted == false && c.IsActive == true).FirstOrDefault();
                if (driver != null)
                {
                    if (driver.Id != person.Id)
                    {
                        throw new Exception("Driver with ID number already exist");
                    }
                }
               
            }

            //Validate Licence Number is unique
            if (person.LicenceNo != null)
            {
                var driver = _context.People.AsNoTracking().Where(c => c.LicenceNo == person.LicenceNo && c.IsDriver == true && c.IsDeleted == false && c.IsActive == true).FirstOrDefault();
                if (driver != null)
                {
                    if (driver.Id != person.Id)
                    {
                        throw new Exception("Driver Licence Number already exist");
                    }
                }
            }
        }

        _context.Update(person);

        // Add Next Person Audit or History Record
        int personVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextPersonAuditVersionId(@personId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@personId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = person.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            personVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var personAudit = person.Adapt<PersonAudit>();
        personAudit.HistoryId = Guid.NewGuid();
        personAudit.VersionId = personVersionId;

        _context.PersonAudits.Add(personAudit);

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<Designation>> GetDesignations()
    => await _designationService.GetAsync(filter: c => c.IsActive);

    public async Task<IEnumerable<Title>> GetTitles()
        => await _titleService.GetAsync(filter: C => C.IsActive);

    public async Task<IEnumerable<Gender>> GetGenders()
        => await _genderService.GetAsync(filter: g => g.IsActive);

    public async Task<IEnumerable<ContactType>> GetContactTypes()
        => await _contactTypeService.GetAsync(filter: g => g.IsActive);

    public async Task<IEnumerable<Person>> GetPersonsByCompany(Guid companyId)
    {
       List<Person> people = await _repositoryService.GetAsync(filter: e => e.IsActive && e.Companies
                .Any(x => x.Id == companyId), includeFunc: a => a.Include(x => x.Companies));

        return people;          
    }

    public async Task<Person> AddPersonToCompanyQuery(Guid personId, Guid companyId)
    {
        if(personId.IsNull() || companyId.IsNull())
            throw new ArgumentNullException(nameof(personId));
        
        Person person = await _repositoryService.GetSingleAsync(filter: e => e.Id == personId);
        Company company = await _companyService.GetSingleAsync(filter: e => e.Id == companyId);
        
        if (person == null)
            throw new ArgumentNullException(nameof(person));

        if (company == null)
            throw new ArgumentNullException(nameof(company));

        person.Companies.Add(company);
        _context.Update(person);
        await _context.SaveChangesAsync();
        return person;
    }

    public async Task<ContactDetail> GetContactDetailById(Guid id)
     => await _contactDetailService.GetByKeyAsync(filter: e => e.Id == id, includeFunc: a => a.Include(x => x.Company).Include(x => x.Person).ThenInclude(x => x.Title)
     .Include(x => x.Person).ThenInclude(x => x.Designation)
     .Include(x => x.Person).ThenInclude(x => x.Gender)
     .Include(x => x.ContactDetailType).Include(x => x.ContactType));

    public async Task<ContactDetail> CreateContactDetail(ContactDetail contactDetail)
    {
        if (contactDetail == null)
            throw new ArgumentNullException(nameof(contactDetail));

        contactDetail.Id = Guid.NewGuid();
        contactDetail.IsActive = true;
        contactDetail.Created = DateTimeOffset.Now;
        contactDetail.Modified = DateTimeOffset.Now;


        await _context.ContactDetails.AddAsync(contactDetail);

        // Add Initial Contact Detail Audit or History Record
        var contactDetailAudit = contactDetail.Adapt<ContactDetailAudit>();
        contactDetailAudit.HistoryId = Guid.NewGuid();
        contactDetailAudit.VersionId = 1;
        _context.ContactDetailAudits.Add(contactDetailAudit);


        await _context.SaveChangesAsync();

        return contactDetail;
    }

    public async Task<bool> UpdateContactDetail(ContactDetail contactDetail)
    {
        if (contactDetail == null)
            throw new ArgumentNullException(nameof(contactDetail));

        contactDetail.Modified = DateTimeOffset.Now;

        _context.ContactDetails.Update(contactDetail);

        // Add Next Contact Detail Audit or History Record
        int contactDetailVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextContactDetailAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = contactDetail.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            contactDetailVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var contactDetailAudit = contactDetail.Adapt<ContactDetailAudit>();
        contactDetailAudit.HistoryId = Guid.NewGuid();
        contactDetailAudit.VersionId = contactDetailVersionId;

        _context.ContactDetailAudits.Add(contactDetailAudit);


        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<IEnumerable<ContactDetail>> GetContactsDetailsByCompanyId(Guid companyId)
    {
        List<ContactDetail> contactsDetails = await _contactDetailService.GetAsync(filter: e => e.IsActive && e.CompanyId == companyId, includeFunc: a => a.Include(x => x.Company).Include(x => x.Person).Include(x => x.ContactDetailType).Include(x => x.ContactType));
        return contactsDetails;
    }

    public async Task<IEnumerable<ContactDetailType>> GetContactDetailTypes()
        => await _contactDetailTypeService.GetAsync(filter: g => g.IsActive);

    public async Task<PersonAudit> GetPersonAuditByIdAndVersionId(Guid id, int versionId)
    => await _personAuditService.GetByKeyAsync(filter: e => e.Id == id && e.VersionId == versionId, includeFunc: query => query.ExtendPersonAuditIncludes());

    public async Task<ContactDetailAudit> GetContactDetailAuditByIdAndVersionId(Guid id, int versionId)
    => await _contactDetailAuditService.GetByKeyAsync(filter: e => e.Id == id && e.VersionId == versionId);

    public async Task<IEnumerable<Person>> GetAllDrivers()
    {
        return await _context.People.AsNoTracking().OrderBy(c=> c.FirstName).Where(c => c.IsDriver == true && c.IsDeleted == false && c.IsActive == true).ToListAsync();
    }
    public async Task<IEnumerable<Person>> GetAllActiveDrivers()
    {
        return await _context.People.AsNoTracking().OrderBy(c => c.FirstName).Where(c => c.IsDriver == true && c.LicenceStatus.Value == true && c.IsDeleted == false && c.IsActive == true).ToListAsync();
    }

    public async Task<bool> SoftDeletePerson(Guid personId, Guid modifiedById)
    {
        bool updated = false;

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                var person = await _context.People.Where(c => c.Id == personId).FirstOrDefaultAsync();

                if (person != null)
                {
                    person.ModifiedBy = modifiedById;
                    person.Modified = DateTimeOffset.Now;
                    person.IsDeleted = true;
                    person.IsActive = false;
                    _context.Entry(person).State = EntityState.Modified;
                    updated = await _context.SaveChangesAsync() > 0;
                    await trans.CommitAsync();
                }
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
        return updated;
    }
}
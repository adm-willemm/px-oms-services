using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Data;
using System.Data.Common;
using System.Data;
using System.Linq.Expressions;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;
using Microsoft.Data.SqlClient;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class ContactService : IContactService
{
    private readonly IRepositoryService<Address> _addressRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IRepositoryService<ContactType> _contactTypeRepository;
    private readonly IRepositoryService<AddressType> _addressTypeRepository;
    private readonly OMSWMSDbContext _context;
    private readonly IRepositoryService<AddressAudit> _addressAuditRepository;
    public ContactService(IRepositoryService<Address> addressRepository, IRepositoryService<Person> personRepository, 
                          IRepositoryService<AddressType> addressTypeRepository, IRepositoryService<ContactType> contactTypeRepository, 
                          OMSWMSDbContext dbContext,
                          IRepositoryService<AddressAudit> addressAuditRepository)
    {
        _addressRepository = addressRepository;
        _personRepository = personRepository;
        _addressTypeRepository = addressTypeRepository;
        _contactTypeRepository = contactTypeRepository;
        _context = dbContext;
        _addressAuditRepository = addressAuditRepository;
    }

    public async Task<Address> CreateAddress(Address model)
    {
        await _context.Addresses.AddAsync(model);

        // Add Initial Address Audit or History Record
        var addressAudit = model.Adapt<AddressAudit>();
        addressAudit.HistoryId = Guid.NewGuid();
        addressAudit.VersionId = 1;
        _context.AddressAudits.Add(addressAudit);

        await _context.SaveChangesAsync();
        return model;
        //=> await _addressRepository.InsertAsync(model);
    }

    public async Task<Tuple<List<Address>, int>> GetAddresses(int page, int pageSize)
    {
        var response = _context.Addresses.AsQueryable();
        response.Where(e => (bool)e.IsActive);                 
        var itemCount = await response.CountAsync();
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Tuple.Create(result, itemCount);
    }

    public async Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId)
    {
        Person personResponse = new();
        var result = await _personRepository.GetSingleAsync(filter: x => x.Id == personId );

        if (result.IsNull())
            return personResponse;

        return result;
    }

    public async Task<ContactType> GetContactTypeById(int id)
    {
        ContactType contactTypeResponse = null;
        var result = await _contactTypeRepository.GetSingleAsync(filter: x => x.Id == id);
        if (result.IsNull())
            return contactTypeResponse;

        return result;
    }

    public async Task<Address> GetAddressById(Guid addressId)
    {
        Address addressResponse = new();
        var result = await _addressRepository.GetSingleAsync(includeFunc: query => query.ExtendAddressIncludes(), filter: x => x.Id == addressId);

        if (result.IsNull())
            return addressResponse;
        return result;
    }

    public async Task<Person> CreatePerson(Person model)
        => await _personRepository.InsertAsync(model);

    public async Task<Person> GetPersonByPersonId(Guid personId)
        => await _personRepository.GetSingleAsync(filter: x => x.Id == personId);

    public async Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = _context.People.AsQueryable();
        //response = response.Where(x => x.CompanyId == companyId);
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<Person> GetPersonByIdNumber(string idNumber)
    => await _personRepository.GetSingleAsync(filter: x => x.IDNumber == idNumber);

    public async Task<Person> GetPersonByCompanyAndIdNumber(Guid companyId, string idNumber)
        => await _personRepository.GetSingleAsync(filter: x => x.IDNumber == idNumber);

    public async Task<IEnumerable<AddressType>> GetAddressTypes()
        => await _addressTypeRepository.GetAsync(filter: x => x.IsActive);

    public async Task<IEnumerable<ContactType>> GetContactTypes()
        => await _contactTypeRepository.GetAsync(filter: x => x.IsActive);

    public async Task<bool> UpdateAddress(Address model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        _context.Addresses.Update(model);

        // Add Next Addresses Audit or History Record
        int addressVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextAddressAuditVersionId(@addressId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@addressId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = model.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            addressVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var addressAudit = model.Adapt<AddressAudit>();
        addressAudit.HistoryId = Guid.NewGuid();
        addressAudit.VersionId = addressVersionId;

        _context.AddressAudits.Add(addressAudit);

        return await _context.SaveChangesAsync() > 0;
        //=> await _addressRepository.UpdateAsync(model);
    }

    public async Task<bool> UpdatePerson(Person model)
        => await _personRepository.UpdateAsync(model);

    public async Task<PageData<Person>> GetAllPersons(PaginationModel pagination, BuildingBlocks.Domain.Filters.GetPersonsFilter filter, CancellationToken token = default)
    {
        Expression<Func<Person, bool>> query_filter = BuildFilterParams(filter);
        return await _personRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendPersonsIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<Person, bool>> BuildFilterParams(BuildingBlocks.Domain.Filters.GetPersonsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<Person, bool>> predicate = e => true;

        //if (filter.CompanyId.HasValue && filter.CompanyId.Value != null)
        //{
        //    predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        //}

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.FirstName.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.FirstName))
        {
            predicate = predicate.And(e => e.FirstName.Contains(filter.FirstName));
        }

        if (!string.IsNullOrEmpty(filter.Surname))
        {
            predicate = predicate.And(e => e.Surname.Contains(filter.Surname));
        }

        if (!string.IsNullOrEmpty(filter.OtherName))
        {
            predicate = predicate.And(e => e.OtherName.Contains(filter.OtherName));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        return predicate;
    }

    public async Task<PageData<Address>> GetAddresses(PaginationModel pagination, Data.Filters.GetAddressesFilter filter, CancellationToken token = default)
    {
        Expression<Func<Address, bool>> query_filter = BuildFilterParams(filter);
        return await _addressRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendAddressIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<Address, bool>> BuildFilterParams(GetAddressesFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<Address, bool>> predicate = e => true;

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }

        if (filter.PersonId.HasValue && filter.PersonId.Value != null)
        {
            predicate = predicate.And(e => e.PersonId == filter.PersonId.Value);
        }

        if (filter.AddressTypeId.HasValue && filter.AddressTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.AddressTypeId == filter.AddressTypeId.Value);
        }

        if (filter.ProvinceId.HasValue && filter.ProvinceId.Value > 0)
        {
            predicate = predicate.And(e => e.ProvinceId == filter.ProvinceId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.City.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.City))
        {
            predicate = predicate.And(e => e.City.Contains(filter.City));
        }

        if (!string.IsNullOrEmpty(filter.PostalCode))
        {
            predicate = predicate.And(e => e.PostalCode.Contains(filter.PostalCode));
        }

        if (filter.SalesAreaId > 0)
        {
            predicate = predicate.And(e => e.SalesAreaId == filter.SalesAreaId);
        }

        if (!string.IsNullOrEmpty(filter.GPSCoOrdinates))
        {
            predicate = predicate.And(e => e.GPSCoOrdinates.Contains(filter.GPSCoOrdinates));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue && filter.IsDeleted.Value != null)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (filter.IsPrimary.HasValue && filter.IsPrimary.Value != null)
        {
            predicate = predicate.And(e => e.IsPrimary == filter.IsPrimary.Value);
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (!string.IsNullOrEmpty(filter.Line1))
        {
            predicate = predicate.And(e => e.Line1.Contains(filter.Line1));
        }

        if (!string.IsNullOrEmpty(filter.Line2))
        {
            predicate = predicate.And(e => e.Line2.Contains(filter.Line2));
        }

        if (!string.IsNullOrEmpty(filter.Line3))
        {
            predicate = predicate.And(e => e.Line3.Contains(filter.Line3));
        }

        if (!string.IsNullOrEmpty(filter.Line4))
        {
            predicate = predicate.And(e => e.Line4.Contains(filter.Line4));
        }


        if (filter.SalesAreaId.HasValue && filter.SalesAreaId.Value > 0)
        {
            predicate = predicate.And(e => e.SalesAreaId == filter.SalesAreaId.Value);
        }

        return predicate;
    }

   public async Task<AddressAudit> GetAddressAuditByIdAndVersionId(Guid id, int versionId)
         => await _addressAuditRepository.GetByKeyAsync(filter: e => e.Id == id && e.VersionId == versionId, includeFunc: query => query.ExtendAddressAuditIncludes());
}
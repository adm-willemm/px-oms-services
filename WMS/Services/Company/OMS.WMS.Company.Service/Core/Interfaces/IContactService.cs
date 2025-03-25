
using BuildingBlocks.Domain.Models;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IContactService
{
    Task<Address> CreateAddress(Address model);
    Task<Address> GetAddressById(Guid addressId);
    Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId);
    Task<Tuple<List<Address>, int>> GetAddresses(int page, int pageSize);
    Task<bool> UpdateAddress(Address model);
    Task<bool> UpdatePerson(Person model);
    Task<Person> CreatePerson(Person model);
    Task<Person> GetPersonByCompanyAndIdNumber(Guid companyId, string idNumber);
    Task<Person> GetPersonByIdNumber(string idNumber);
    Task<Person> GetPersonByPersonId(Guid personId);
    Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize);
    Task<IEnumerable<AddressType>> GetAddressTypes();
    Task<IEnumerable<ContactType>> GetContactTypes();
    Task<ContactType> GetContactTypeById(int id);
    Task<PageData<Person>> GetAllPersons(PaginationModel pagination, BuildingBlocks.Domain.Filters. GetPersonsFilter filter, CancellationToken token = default);

    Task<PageData<Address>> GetAddresses(PaginationModel Pagination, Data.Filters.GetAddressesFilter filter, CancellationToken token = default);

    Task<AddressAudit> GetAddressAuditByIdAndVersionId(Guid id, int versionId);
}
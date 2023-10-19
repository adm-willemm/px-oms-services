using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IContactService
{
    Task<Address> CreateAddress(Address address);
    Task<Address> GetAddressById(Guid addressId);
    Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId);
    Task<Tuple<List<Address>, int>> GetAddresses(int page, int pageSize);
    Task<bool> UpdateAddress(Address address);
    Task<bool> UpdatePerson(Person person);
    Task<Person> CreatePerson(CreatePersonRequest createPersonRequest);
    Task<Person> GetPersonByIdNumber(string idNumber);
    Task<Person> GetPersonByPersonId(Guid personId);
    Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize);
    Task<IEnumerable<AddressType>> GetAddressTypes();
    Task<IEnumerable<ContactType>> GetContactTypes();
    Task<ContactType> GetContactTypeById(int id);
}
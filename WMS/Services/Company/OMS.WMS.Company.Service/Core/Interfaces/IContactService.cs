using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IContactService
{
    Task<Address> CreateAddress(Address model);
    Task<Address> GetAddressById(Guid addressId);
    Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId);
    Task<IEnumerable<Address>> GetAddresses(int page, int pageSize);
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
}
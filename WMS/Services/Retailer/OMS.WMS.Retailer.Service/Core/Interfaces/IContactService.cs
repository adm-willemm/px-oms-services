using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IContactService
{
    Task<Address> CreateAddress(CreateAddressRequest createAddressRequest);
    Task<Address> GetAddressById(Guid addressId);
    Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId);
    Task<IEnumerable<Address>> GetAddresses(int page, int pageSize);
    Task<bool> UpdateAddress(Address address);
    Task<bool> UpdatePerson(Person person);
    Task<Person> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId);
    Task<Person> GetPersonByIdNumber(string idNumber);
    Task<Person> GetPersonByPersonId(Guid personId);
    Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId, int page, int pageSize);
    //Task<Address> GetAddressByLinkId(string linkId);
    Task<IEnumerable<Region>> GetRegions();
    Task<IEnumerable<AddressType>> GetAddressTypes();
    Task<IEnumerable<ContactType>> GetContactTypes();
    Task<ContactType> GetContactTypeById(int id);
}
using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface IContactService
{
    Task<Address> CreateAddress(CreateAddressRequest createAddressRequest);
    Task<Address> GetAddressById(Guid addressId);
    Task<IEnumerable<Address>> GetAddresses();
    Task<Person> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId);
    Task<Person> GetPersonByIdNumber(string idNumber);
    Task<Person> GetPersonByPersonId(Guid personId);
    Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId);
    Task<Address> GetAddressByLinkId(string linkId);
    Task<IEnumerable<Region>> GetRegions();
    Task<IEnumerable<AddressType>> GetAddressTypes();
    Task<IEnumerable<ContactType>> GetContactTypes();
}
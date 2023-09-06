using OMS.WMS.Retailer.Data;
using Mapster;
using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Contact;
using BuildingBlocks.Infrastructure.ExtensionsManager;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class ContactService : IContactService
{
    private readonly IRepositoryService<Address> _addressRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IRepositoryService<Region> _regionRepository;
    private readonly IRepositoryService<ContactType> _contactTypeRepository;
    private readonly IRepositoryService<AddressType> _addressTypeRepository;
    public ContactService(IRepositoryService<Address> addressRepository, IRepositoryService<Person> personRepository, 
                          IRepositoryService<Region> regionRepository, IRepositoryService<AddressType> addressTypeRepository,
                          IRepositoryService<ContactType> contactTypeRepository)
    {
        _addressRepository = addressRepository;
        _personRepository = personRepository;
        _regionRepository = regionRepository;
        _addressTypeRepository = addressTypeRepository;
        _contactTypeRepository = contactTypeRepository;
    }

    public async Task<Address> CreateAddress(CreateAddressRequest createAddressRequest)
    => await _addressRepository.InsertAsync(createAddressRequest.ToAddressDto().Adapt<Address>());

    public async Task<IEnumerable<Address>> GetAddresses()
   => await _addressRepository.GetAllAsync(x => x.IsActive);

    public async Task<Address> GetAddressById(Guid addressId)
    {
        Address addressResponse = new();
        var result = await _addressRepository.GetAsync(x => x.Id == addressId);

        if (result.IsNull())
            return addressResponse;
        return result;
    }

    public async Task<Person> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId)
    => await _personRepository.InsertAsync(createPersonRequest.ToPersonDto(companyId).Adapt<Person>());

    public async Task<Person> GetPersonByPersonId(Guid personId)
    => await _personRepository.GetAsync(x => x.Id == personId);

    public async Task<IEnumerable<Person>> GetAllPersonsByCompanyId(Guid companyId)
    => await _personRepository.GetAllAsync(x => x.CompanyId == companyId);

    public async Task<Address> GetAddressByLinkId(string linkId)
    => await _addressRepository.GetAsync(x => x.LinkId == linkId);

    public async Task<Person> GetPersonByIdNumber(string idNumber)
    => await _personRepository.GetAsync(x => x.IDNumber == idNumber);

    public async Task<IEnumerable<Region>> GetRegions()
    => await _regionRepository.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<AddressType>> GetAddressTypes()
    => await _addressTypeRepository.GetAllAsync(x => x.IsActive);

    public async Task<IEnumerable<ContactType>> GetContactTypes()
    => await _contactTypeRepository.GetAllAsync(x => x.IsActive);
}
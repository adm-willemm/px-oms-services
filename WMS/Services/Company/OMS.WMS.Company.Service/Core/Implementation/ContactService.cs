using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class ContactService : IContactService
{
    private readonly IRepositoryService<Address> _addressRepository;
    private readonly IRepositoryService<Person> _personRepository;
    private readonly IRepositoryService<ContactType> _contactTypeRepository;
    private readonly IRepositoryService<AddressType> _addressTypeRepository;
    private readonly OMSWMSDbContext _context;
    public ContactService(IRepositoryService<Address> addressRepository, IRepositoryService<Person> personRepository, 
                          IRepositoryService<AddressType> addressTypeRepository, IRepositoryService<ContactType> contactTypeRepository, 
                          OMSWMSDbContext dbContext)
    {
        _addressRepository = addressRepository;
        _personRepository = personRepository;
        _addressTypeRepository = addressTypeRepository;
        _contactTypeRepository = contactTypeRepository;
        _context = dbContext;
    }

    public async Task<Address> CreateAddress(Address model)
        => await _addressRepository.InsertAsync(model);

    public async Task<IEnumerable<Address>> GetAddresses(int page, int pageSize)
    {
        var response = _context.Addresses.AsQueryable();
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<Person> GetPersonByCompanyId(Guid personId, Guid companyId)
    {
        Person personResponse = new();
        var result = await _personRepository.GetSingleAsync(filter: x => x.Id == personId && x.CompanyId == companyId);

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
        var result = await _addressRepository.GetSingleAsync(filter: x => x.Id == addressId);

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
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<Person> GetPersonByIdNumber(string idNumber)
    => await _personRepository.GetSingleAsync(filter: x => x.IDNumber == idNumber);

    public async Task<Person> GetPersonByCompanyAndIdNumber(Guid companyId, string idNumber)
        => await _personRepository.GetSingleAsync(filter: x => x.CompanyId == companyId && x.IDNumber == idNumber);

    public async Task<IEnumerable<AddressType>> GetAddressTypes()
        => await _addressTypeRepository.GetAsync(filter: x => x.IsActive);

    public async Task<IEnumerable<ContactType>> GetContactTypes()
        => await _contactTypeRepository.GetAsync(filter: x => x.IsActive);

    public async Task<bool> UpdateAddress(Address model)
        => await _addressRepository.UpdateAsync(model);

    public async Task<bool> UpdatePerson(Person model)
        => await _personRepository.UpdateAsync(model);
}
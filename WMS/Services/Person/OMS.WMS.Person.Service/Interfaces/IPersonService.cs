
namespace OMS.WMS.Person.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Person.Data.Filters;
using System.Threading.Tasks;

public interface IPersonService
{
    Task<Person> GetPersonById(Guid id);
    Task<Person> CreatePerson(Person person);
    Task<PageData<Person>> GetAllPersons(PaginationModel Pagination, Data.Filters.GetPersonsFilter filter, CancellationToken token = default);
    Task<bool> UpdatePerson(Person person);
    Task<IEnumerable<Designation>> GetDesignations();
    Task<IEnumerable<Title>> GetTitles();
    Task<IEnumerable<Gender>> GetGenders();
    Task<IEnumerable<Person>> GetPersonsByCompany(Guid companyId);   
    Task<Person> AddPersonToCompanyQuery(Guid personId, Guid companyId);    
    Task<IEnumerable<ContactType>> GetContactTypes();

    Task<ContactDetail> GetContactDetailById(Guid id);

    Task<ContactDetail> CreateContactDetail(ContactDetail contactDetail);

    Task<bool> UpdateContactDetail(ContactDetail contactDetail);
    Task<IEnumerable<ContactDetail>> GetContactsDetailsByCompanyId(Guid companyId);

    Task<IEnumerable<ContactDetailType>> GetContactDetailTypes();

    Task<PageData<ContactDetail>> GetAllContactsDetails(PaginationModel Pagination, Data.Filters.GetContactsDetailsFilter filter, CancellationToken token = default);

    Task<PersonAudit> GetPersonAuditByIdAndVersionId(Guid id, int versionId);

    Task<ContactDetailAudit> GetContactDetailAuditByIdAndVersionId(Guid id, int versionId);

    Task<PageData<Person>> GetAllContactsDetailsPersons(PaginationModel Pagination, GetContactsDetailsFilter filter, CancellationToken token = default);

    Task<IEnumerable<Person>> GetAllDrivers();

    Task<IEnumerable<Person>> GetAllActiveDrivers();

    Task<bool> SoftDeletePerson(Guid personId, Guid modifiedById);
}
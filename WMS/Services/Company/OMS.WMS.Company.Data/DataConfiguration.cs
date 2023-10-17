using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Data;
using BuildingBlocks.Domain.Entities;

public static class DataConfiguration
{
    #region Address

    public static CompanyAddressDto ToCompanyAddressDto(this CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    => new()
    {
        AddressId = createCompanyAddressRequest.AddressId,
        AddressTypeId = createCompanyAddressRequest.AddressTypeId,
        IsPrimary = createCompanyAddressRequest.IsPrimary,
        CompanyId = companyId
    };        
  
    #endregion

    #region Person
    public static Person ToPerson(this CreatePersonRequest createPersonRequest, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        Department = createPersonRequest.Department,
        DesignationId = createPersonRequest.DesignationId,
        DOB = createPersonRequest.DOB,
        EmployeeNumber = createPersonRequest.EmployeeNumber,
        FirstName = createPersonRequest.FirstName,
        GenderId = createPersonRequest.GenderId,
        IDNumber = createPersonRequest.IDNumber,
        OtherName = createPersonRequest.OtherName,
        PassportNumber = createPersonRequest.PassportNumber,
        Surname = createPersonRequest.Surname,
        TitleId = createPersonRequest.TitleId,
    };

    public static CompanyContactPerson ToCompanyContactPersonDto(this CreateCompanyContactPersonRequest createCompanyContactPersonRequest, Guid companyId)
    => new()
    {
        CompanyId = companyId,
        ContactTypeId = createCompanyContactPersonRequest.ContactTypeId,
        PersonId = createCompanyContactPersonRequest.PersonId,
        IsPrimary = createCompanyContactPersonRequest.IsPrimary
    };

    #endregion
}
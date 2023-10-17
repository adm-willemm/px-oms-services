using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Requests.Address;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Data.Requests.Contact;
using OMS.WMS.Company.Data.Requests.RetailerNotes;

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

    public static Address ToAddress(this CreateAddressRequest createAddressRequest)
    => new()
    {           
        City = createAddressRequest.City,
        GPSCoOrdinates = createAddressRequest?.GPSCoOrdinates,
        Line1 = createAddressRequest.Line1,
        Line2 = createAddressRequest.Line2,
        Line3 = createAddressRequest.Line3,
        Line4 = createAddressRequest.Line4,
        PostalCode = createAddressRequest.PostalCode,
        RegionId = createAddressRequest.RegionId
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

    #region RetailerNotes
    public static RetailerNote ToRetailerNotesDb(this CreateRetailerNoteRequest request)
    => new()
    {
        RetailerId = request.RetailerId,
        Description = request.Description,
    };

    #endregion    
}
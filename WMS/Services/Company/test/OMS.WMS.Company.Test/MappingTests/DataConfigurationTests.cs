using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Test.MappingTests;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using Mapster;

public class DataConfigurationTests
{
    [Fact]
    public void ToRetailerDto_ShouldCreateRetailerDto_WithCorrectProperties()
    {
        // Arrange
        var request = new CreateRetailerProfileRequest
        {
            CompanyId = Guid.NewGuid(),
            RetailerTypeId = 1,
            FinancialClassId = 2,
        };

        // Act
        var result = request.Adapt<RetailerProfileDto>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.CompanyId, result.CompanyId);
        Assert.Equal(request.RetailerTypeId, result.RetailerTypeId);
        Assert.Equal(request.FinancialClassId, result.FinancialClassId);
    }
    [Fact]
    public void ToRetailerTellerDto_ReturnsCorrectRetailerTellerDto()
    {
        // Arrange
        var request = new CreateTellerRequest
        {
            CompanyId = Guid.NewGuid(),
            DefaultLangCode = "en",
            FinancialClass = "ClassA",
            TellerType = "TypeA",
            TellerNumber = "123",
            TemplateName = "Template1",
            IsSST = true
        };

        // Act
        var result = request.Adapt<RetailerTellerDto>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.DefaultLangCode, result.DefaultLangCode);
        Assert.Equal(request.FinancialClass, result.FinancialClass);
        Assert.Equal(request.TellerType, result.TellerType);
        Assert.Equal(request.TellerNumber, result.TellerNumber);
        Assert.Equal(request.TemplateName, result.TemplateName);
        Assert.Equal(request.CompanyId, result.CompanyId);
        Assert.Equal(request.IsSST, result.IsSST);
    }
    [Fact]
    public void ToRetailerTerminalDto_ReturnsCorrectRetailerTerminalDto()
    {
        // Arrange
        var request = new CreateTerminalRequest
        {
            TemplateName = "Template1",
            TerminalNumber = "1234",
            FinancialClass = "ClassA",
            CommisionClass = "ClassB",
            ActivationDate = DateTime.Now,
            TerminalTypeId = 1,
            RetailerTellerId = Guid.NewGuid(),
             RetailerId = Guid.NewGuid()
        };

        // Act
        var result = request.Adapt<RetailerTerminalDto>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.TemplateName, result.TemplateName);
        Assert.Equal(request.TerminalNumber, result.TerminalNumber);
        Assert.Equal(request.FinancialClass, result.FinancialClass);
        Assert.Equal(request.CommisionClass, result.CommisionClass);
        Assert.Equal(request.ActivationDate, result.ActivationDate);
        Assert.Equal(request.TerminalTypeId, result.TerminalTypeId);
        Assert.Equal(request.RetailerId, result.CompanyId);
        Assert.Equal(request.RetailerTellerId, result.RetailerTellerId);
    }
    [Fact]
    public void ToCompanyDto_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var request = new CreateCompanyRequest
        {
            Id = Guid.NewGuid(),
            BBBEEAffidavit = true,
            BBBEECertificate = true,
            BusinessCategory = "BusinessCategory",
            CKRegNo = "CKRegNo",
            Code = "Code",
            CompanyTypeId = 1,
            EvoClientId = "EvoClientId",
            EvoIntegrated = "true",
            IsExported = false,
            IsVatRegistered = true,
            LibraryDir = "LibraryDir",
            MerchantId = "MerchantId",
            RegionId = Guid.NewGuid(),
            CompanyName = "RetailerName",
            SequenceNumber = "123",
            TaxName = "TaxName",
            TradingAs = "TradingAs",
            VatRegNumber = "VatRegNumber"
        };

        // Act
        var result = request.Adapt<CompanyDto>();

        // Assert
        Assert.Equal(request.Id, result.Id);
        Assert.Equal(request.BBBEEAffidavit, result.BBBEEAffidavit);
        Assert.Equal(request.BBBEECertificate, result.BBBEECertificate);
        Assert.Equal(request.BusinessCategory, result.BusinessCategory);
        Assert.Equal(request.CKRegNo, result.CKRegNo);
        Assert.Equal(request.Code, result.Code);
        Assert.Equal(request.CompanyTypeId, result.CompanyTypeId);
        Assert.Equal(request.EvoClientId, result.EvoClientId);
        Assert.Equal(request.EvoIntegrated, result.EvoIntegrated);
        Assert.Equal(request.IsExported, result.IsExported);
        Assert.Equal(request.IsVatRegistered, result.IsVatRegistered);
        Assert.Equal(request.LibraryDir, result.LibraryDir);
        Assert.Equal(request.MerchantId, result.MerchantId);
        Assert.Equal(request.RegionId, result.RegionId);
        Assert.Equal(request.CompanyName, result.CompanyName);
        Assert.Equal(request.SequenceNumber, result.SequenceNumber);
        Assert.Equal(request.TaxName, result.TaxName);
        Assert.Equal(request.TradingAs, result.TradingAs);
        Assert.Equal(request.VatRegNumber, result.VatRegNumber);
    }
    [Fact]
    public void ToCompanyBranchDto_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var request = new CreateCompanyBranchRequest
        {
            BBBEEAffidavit = true,
            BBBEECertificate = true,
            BusinessCategory = "BusinessCategory",
            CKRegNo = "CKRegNo",
            Code = "Code",
            CompanyTypeId = 1,
            EvoClientId = "EvoClientId",
            EvoIntegrated = "true",
            IsExported = false,
            IsVatRegistered = true,
            LibraryDir = "LibraryDir",
            MerchantId = "MerchantId",
            RegionId = Guid.NewGuid(),
            CompanyName = "RetailerName",
            SequenceNumber = "123",
            TaxName = "TaxName",
            TradingAs = "TradingAs",
            VatRegNumber = "VatRegNumber"
        };

        // Act
        var result = request.Adapt<CompanyDto>();

        // Assert
        Assert.Equal(request.BBBEEAffidavit, result.BBBEEAffidavit);
        Assert.Equal(request.BBBEECertificate, result.BBBEECertificate);
        Assert.Equal(request.BusinessCategory, result.BusinessCategory);
        Assert.Equal(request.CKRegNo, result.CKRegNo);
        Assert.Equal(request.Code, result.Code);
        Assert.Equal(request.CompanyTypeId, result.CompanyTypeId);
        Assert.Equal(request.EvoClientId, result.EvoClientId);
        Assert.Equal(request.EvoIntegrated, result.EvoIntegrated);
        Assert.Equal(request.IsExported, result.IsExported);
        Assert.Equal(request.IsVatRegistered, result.IsVatRegistered);
        Assert.Equal(request.LibraryDir, result.LibraryDir);
        Assert.Equal(request.MerchantId, result.MerchantId);
        Assert.Equal(request.RegionId, result.RegionId);
        Assert.Equal(request.CompanyName, result.CompanyName);
        Assert.Equal(request.SequenceNumber, result.SequenceNumber);
        Assert.Equal(request.TaxName, result.TaxName);
        Assert.Equal(request.TradingAs, result.TradingAs);
        Assert.Equal(request.VatRegNumber, result.VatRegNumber);
    }
    [Fact]
    public void ToCompanyAddressDto_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var createRequest = new CreateCompanyAddressRequest
        {
            CompanyId = Guid.NewGuid(),
            AddressId = Guid.NewGuid(),
            AddressTypeId = 456,
            IsPrimary = true
        };

        // Act
        var result = createRequest.Adapt<CompanyAddressDto>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createRequest.AddressId, result.AddressId);
        Assert.Equal(createRequest.AddressTypeId, result.AddressTypeId);
        Assert.Equal(createRequest.IsPrimary, result.IsPrimary);
        Assert.Equal(createRequest.CompanyId, result.CompanyId);
    }

    [Fact]
    public void ToAddressDto_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var createAddressRequest = new CreateAddressRequest
        {
            AddressTypeId = 1,
            City = "Test City",
            GPSCoOrdinates = "123.456,789.012",
            Line1 = "Test Address Line 1",
            Line2 = "Test Address Line 2",
            Line3 = "Test Address Line 3",
            Line4 = "Test Address Line 4",
            PostalCode = "12345",
            RegionId = Guid.NewGuid()
        };

        // Act
        var result = createAddressRequest.Adapt<Address>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createAddressRequest.City, result.City);
        Assert.Equal(createAddressRequest.GPSCoOrdinates, result.GPSCoOrdinates);
        Assert.Equal(createAddressRequest.Line1, result.Line1);
        Assert.Equal(createAddressRequest.Line2, result.Line2);
        Assert.Equal(createAddressRequest.Line3, result.Line3);
        Assert.Equal(createAddressRequest.Line4, result.Line4);
        Assert.Equal(createAddressRequest.PostalCode, result.PostalCode);
        Assert.Equal(createAddressRequest.RegionId, result.RegionId);
    }

    [Fact]
    public void ToPersonDto_MapsPropertiesCorrectly()
    {
        // Arrange
        var createPersonRequest = new CreatePersonRequest
        {
            CompanyId = Guid.NewGuid(),
            Department = "HR",
            DesignationId = 123,
            DOB = new DateTime(1990, 5, 15),
            EmployeeNumber = "EMP001",
            FirstName = "John",
            GenderId = 1,
            IDNumber = "1234567890",
            OtherName = "Doe",
            PassportNumber = "PASS123",
            Surname = "Smith",
            TitleId = 10
        };

        // Act
        var result = createPersonRequest.Adapt<Person>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createPersonRequest.CompanyId, result.CompanyId);
        Assert.Equal(createPersonRequest.Department, result.Department);
        Assert.Equal(createPersonRequest.DesignationId, result.DesignationId);
        Assert.Equal(createPersonRequest.DOB, result.DOB);
        Assert.Equal(createPersonRequest.EmployeeNumber, result.EmployeeNumber);
        Assert.Equal(createPersonRequest.FirstName, result.FirstName);
        Assert.Equal(createPersonRequest.GenderId, result.GenderId);
        Assert.Equal(createPersonRequest.IDNumber, result.IDNumber);
        Assert.Equal(createPersonRequest.OtherName, result.OtherName);
        Assert.Equal(createPersonRequest.PassportNumber, result.PassportNumber);
        Assert.Equal(createPersonRequest.Surname, result.Surname);
        Assert.Equal(createPersonRequest.TitleId, result.TitleId);
    }

    [Fact]
    public void ToCompanyContactPersonDto_ShouldReturnCorrectCompanyContactPerson()
    {
        // Arrange
        var createCompanyContactPersonRequest = new CreateCompanyContactPersonRequest
        {
            CompanyId = Guid.NewGuid(),
            ContactTypeId = 1,
            PersonId = Guid.NewGuid(),
            IsPrimary = true
        };

        // Act
        var result = createCompanyContactPersonRequest.Adapt<CompanyContactPersonDto>();

        // Assert
        Assert.Equal(createCompanyContactPersonRequest.CompanyId, result.CompanyId);
        Assert.Equal(createCompanyContactPersonRequest.ContactTypeId, result.ContactTypeId);
        Assert.Equal(createCompanyContactPersonRequest.PersonId, result.PersonId);
        Assert.Equal(createCompanyContactPersonRequest.IsPrimary, result.IsPrimary);
    }
}
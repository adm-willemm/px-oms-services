using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Test.MappingTests;
using BuildingBlocks.Domain.Entities;

public class DataConfigurationTests
{
    [Fact]
    public void ToRetailerDto_ShouldCreateRetailerDto_WithCorrectProperties()
    {
        // Arrange       
        var request = new CreateRetailerProfileRequest
        {
            RetailerTypeId = 1,
            FinancialClassId = 2,
             CompanyId = Guid.NewGuid()
        };
        

        // Act
        var result = request.ToRetailerDb();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.CompanyId, result.CompanyId);
        Assert.Equal(request.RetailerTypeId, result.RetailerTypeId);
        Assert.Equal(request.FinancialClassId, result.FinancialClassId);
    }

    [Fact]
    public void ToRetailerDto_NullRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateRetailerProfileRequest request = null;

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => request.ToRetailerDb());
    }

    [Fact]
    public void ToRetailerTellerDto_ReturnsCorrectRetailerTellerDto()
    {
        // Arrange
        var request = new CreateTellerRequest
        {
            DefaultLangCode = "en",
            FinancialClass = "ClassA",
            TellerType = "TypeA",
            TellerNumber = "123",
            TemplateName = "Template1",
            IsSST = true,
            RetailerId = Guid.NewGuid()
        };

        

        // Act
        var result = request.ToRetailerTellerDto();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.DefaultLangCode, result.DefaultLangCode);
        Assert.Equal(request.FinancialClass, result.FinancialClass);
        Assert.Equal(request.TellerType, result.TellerType);
        Assert.Equal(request.TellerNumber, result.TellerNumber);
        Assert.Equal(request.TemplateName, result.TemplateName);
        Assert.Equal(request.RetailerId, result.CompanyId);
        Assert.Equal(request.IsSST, result.IsSST);
    }

    [Fact]
    public void ToRetailerTellerDto_NullRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateTellerRequest request = null;

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => request.ToRetailerTellerDto());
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
        var result = request.ToRetailerTerminalDto();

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
    public void ToRetailerTerminalDto_NullRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateTerminalRequest request = null;

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => request.ToRetailerTerminalDto());
    }

    [Fact]
    public void ToCompanyAddressDto_ShouldMapPropertiesCorrectly()
    {
        // Arrange
        var createRequest = new CreateCompanyAddressRequest
        {
            AddressId = Guid.NewGuid(),
            AddressTypeId = 456,
            IsPrimary = true
        };

        var companyId = Guid.NewGuid();

        // Act
        var result = createRequest.ToCompanyAddressDto(companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createRequest.AddressId, result.AddressId);
        Assert.Equal(createRequest.AddressTypeId, result.AddressTypeId);
        Assert.Equal(createRequest.IsPrimary, result.IsPrimary);
        Assert.Equal(companyId, result.CompanyId);
    }

    [Fact]
    public void ToCompanyAddressDto_With_NullCreateRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateCompanyAddressRequest createRequest = null;
        var companyId = Guid.NewGuid();

       // Act & Assert
       Assert.Throws<NullReferenceException>(() => createRequest.ToCompanyAddressDto(companyId));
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
        var result = createAddressRequest.ToAddress();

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
    public void ToAddressDto_With_NullCreateRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateAddressRequest createRequest = null;
      
        // Act & Assert
        Assert.Throws<NullReferenceException>(() => createRequest.ToAddress());
    }

    [Fact]
    public void ToPersonDto_MapsPropertiesCorrectly()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createPersonRequest = new CreatePersonRequest
        {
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
        var result = createPersonRequest.ToPerson(companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(companyId, result.CompanyId);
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
    public void ToPersonDto_With_NullCreateRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreatePersonRequest createRequest = null;
        var companyId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => createRequest.ToPerson(companyId));
    }

    [Fact]
    public void ToCompanyContactPersonDto_ShouldReturnCorrectCompanyContactPerson()
    {
        // Arrange
        var createCompanyContactPersonRequest = new CreateCompanyContactPersonRequest
        {
            ContactTypeId = 1,
            PersonId = Guid.NewGuid(),
            IsPrimary = true
        };
        var companyId = Guid.NewGuid();

        // Act
        var result = createCompanyContactPersonRequest.ToCompanyContactPersonDto(companyId);

        // Assert
        Assert.Equal(companyId, result.CompanyId);
        Assert.Equal(createCompanyContactPersonRequest.ContactTypeId, result.ContactTypeId);
        Assert.Equal(createCompanyContactPersonRequest.PersonId, result.PersonId);
        Assert.Equal(createCompanyContactPersonRequest.IsPrimary, result.IsPrimary);
    }

    [Fact]
    public void ToCompanyContactPersonDto_With_NullCreateRequest_ThrowsNullReferenceException()
    {
        // Arrange
        CreateCompanyContactPersonRequest createRequest = null;
        var companyId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => createRequest.ToCompanyContactPersonDto(companyId));
    }
}
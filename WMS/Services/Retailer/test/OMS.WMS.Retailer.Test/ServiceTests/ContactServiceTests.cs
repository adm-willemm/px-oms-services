using OMS.WMS.Data;
using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Test.ServiceTests;

public class ContactServiceTests
{
    private readonly Mock<IRepositoryService<Address>> _repositoryAddressMock;
    private readonly Mock<IRepositoryService<Person>> _repositoryPersonMock;
    private readonly Mock<IRepositoryService<Region>> _regionRepositoryMock;
    private readonly Mock<IRepositoryService<AddressType>> _addressTypeRepositoryMock;
    private readonly Mock<IRepositoryService<ContactType>> contactTypeRepositoryMock;
    private readonly Mock<OMSWMSDbContext> _context;
    private readonly IContactService _contactService;
    public ContactServiceTests()
    {
        _repositoryAddressMock = new  Mock<IRepositoryService<Address>>();
        _repositoryPersonMock = new Mock <IRepositoryService<Person>>();
        _regionRepositoryMock = new Mock<IRepositoryService<Region>>();
        _addressTypeRepositoryMock = new Mock<IRepositoryService<AddressType>>();
        _contactService = new ContactService(_repositoryAddressMock.Object, _repositoryPersonMock.Object,
                        _regionRepositoryMock.Object, _addressTypeRepositoryMock.Object, contactTypeRepositoryMock.Object,
                        _context.Object);
    }

    [Fact]
    public async Task CreateAddress_Success()
    {
        // Arrange
        var addressTypeId = 2;
        var regionId = Guid.NewGuid();
        var createAddressRequest = new CreateAddressRequest
        {
            AddressTypeId = addressTypeId,
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249"
        };

        var expectedResult = new Address
        {
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249"
        };

        _repositoryAddressMock.Setup(repo => repo.InsertAsync(It.IsAny<Address>(), default)).ReturnsAsync(expectedResult);

        // Act
        var result = await _contactService.CreateAddress(createAddressRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task CreateAddress_Error()
    {
        // Arrange
        var addressTypeId = 2;
        var regionId = Guid.NewGuid();
        var createAddressRequest = new CreateAddressRequest
        {
            AddressTypeId = addressTypeId,
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249",
            LinkId = "https://www.linkedmaps.com"
        };

        _repositoryAddressMock.Setup(repo => repo.InsertAsync(It.IsAny<Address>(), default)).ThrowsAsync(new Exception("Repository error"));

        // Act and Assert
        await Assert.ThrowsAsync<Exception>(async () => await _contactService.CreateAddress(createAddressRequest));
    }

    [Fact]
    public async Task CreatePerson_Success()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var dob = DateTime.Now.AddYears(-18);
        var createPersonRequest = new CreatePersonRequest
        {
            Department = "Operations",
            DesignationId = 2,
            DOB = dob,
            EmployeeNumber = "RETUIS1244",
            FirstName = "Test",
            GenderId = 2,
            IDNumber = "123GHD12",
            OtherName = "Test",
            PassportNumber = "Test",
            Surname = "Test",
            TitleId = 2
        };

        var expectedResult = new Person
        {
            Department = "Operations",
            DesignationId = 2,
            DOB = dob,
            EmployeeNumber = "RETUIS1244",
            FirstName = "Test",
            GenderId = 2,
            IDNumber = "123GHD12",
            OtherName = "Test",
            PassportNumber = "Test",
            Surname = "Test",
            TitleId = 2,
            CompanyId = companyId
        };

        _repositoryPersonMock.Setup(repo => repo.InsertAsync(It.IsAny<Person>(), default)).ReturnsAsync(expectedResult);

        // Act
        var result = await _contactService.CreatePerson(createPersonRequest, companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task CreatePerson_Error()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var dob = DateTime.Now.AddYears(-18);
        var createPersonRequest = new CreatePersonRequest
        {
            Department = "Operations",
            DesignationId = 2,
            DOB = dob,
            EmployeeNumber = "RETUIS1244",
            FirstName = "Test",
            GenderId = 2,
            IDNumber = "123GHD12",
            OtherName = "Test",
            PassportNumber = "Test",
            Surname = "Test",
            TitleId = 2
        };

        _repositoryPersonMock.Setup(repo => repo.InsertAsync(It.IsAny<Person>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(async () => await _contactService.CreatePerson(createPersonRequest, companyId));
    }

    [Fact]
    public async Task GetAddressByLinkId_Success()
    {
        // Arrange
        string validLinkId = "https://www.linkedmaps.com";
        var regionId = Guid.NewGuid();
        var expectedResult = new Address
        {
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249"

        };
        _repositoryAddressMock
            .Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Address, bool>>>(), default))
            .ReturnsAsync(expectedResult);

        // Act
        throw new NotSupportedException("'linkid' has been removed");
        //var result = await _contactService.GetAddressByLinkId(validLinkId);

        //// Assert
        //Assert.NotNull(result);
        //Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task GetAddressByLinkId_NotFound()
    {
        // Arrange
        string invalidLinkId = "https://www.linkedmaps.com";
        _repositoryAddressMock
            .Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Address, bool>>>(), default))
            .ReturnsAsync((Address)null);

        // Act
        throw new NotSupportedException("'linkid' has been removed");
        //var result = await _contactService.GetAddressByLinkId(invalidLinkId);

        //// Assert
        //Assert.Null(result);
    }

    [Fact]
    public async Task GetAddressByLinkId_ErrorResponse()
    {
        // Arrange
        string errorLinkId = "errorLinkId";
        var expectedException = new Exception("Some error occurred during repository query.");
        _repositoryAddressMock
            .Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Address, bool>>>(), default))
            .ThrowsAsync(expectedException);

        // Act & Assert
        throw new NotSupportedException("'linkid' has been removed");
        //await Assert.ThrowsAsync<Exception>(() => _contactService.GetAddressByLinkId(errorLinkId));
    }

    [Fact]
    public async Task GetPersonByIdNumber_Success()
    {
        // Arrange
        var idNumber = "123GHD12";
        var companyId = Guid.NewGuid();
        var dob = DateTime.Now.AddYears(-18);        

        var expectedResult = new Person
        {
            Department = "Operations",
            DesignationId = 2,
            DOB = dob,
            EmployeeNumber = "RETUIS1244",
            FirstName = "Test",
            GenderId = 2,
            IDNumber = "123GHD12",
            OtherName = "Test",
            PassportNumber = "Test",
            Surname = "Test",
            TitleId = 2,
            CompanyId = companyId
        };

        _repositoryPersonMock.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Person, bool>>>(), default))
            .ReturnsAsync(expectedResult);


        // Act
        var result = await _contactService.GetPersonByIdNumber(idNumber);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task GetPersonByIdNumber_NotFound()
    {
        // Arrange
        var idNumber = "123456789";

        _repositoryPersonMock.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Person, bool>>>(), default))
             .ReturnsAsync((Person)null);

        // Act
        var result = await _contactService.GetPersonByIdNumber(idNumber);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPersonByIdNumber_ErrorResponse()
    {
        // Arrange
        var idNumber = "123456789";

        _repositoryPersonMock.Setup(repo => repo.GetAsync(It.IsAny<Expression<Func<Person, bool>>>(), default))
             .ThrowsAsync(new Exception("Error occurred while fetching data."));

       // Act & Assert
       await Assert.ThrowsAsync<Exception>(() => _contactService.GetPersonByIdNumber(idNumber));
    }
}
using BuildingBlocks.Domain.Models;
using OMS.WMS.Retailer.Data.Requests.Contact;
using OMS.WMS.Retailer.Service.Command.Contacts;

namespace OMS.WMS.Retailer.Test.ControllerTests;

public class ContactsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly ContactsController _contactsController;
    public ContactsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _contactsController = new ContactsController(_mediatorMock.Object);
    }

    [Fact]
    public async Task CreateAddress_Successful()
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

        var expectedResult = new AddressDto
        {
            AddressTypeId = addressTypeId,
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249",
            LinkId = "https://www.linkedmaps.com"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _contactsController.CreateAddress(createAddressRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateAddress_AlreadyExists_ReturnsConflict()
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

        var expectedResult = new AddressDto
        {
            AddressTypeId = addressTypeId,
            RegionId = regionId,
            City = "CapeTown",
            PostalCode = "ETY-1249",
            LinkId = "https://www.linkedmaps.com"
        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _contactsController.CreateAddress(createAddressRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateAddress_ErrorDuringCreation()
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

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _contactsController.CreateAddress(createAddressRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreatePerson_Successful()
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

        var expectedResult = new PersonDto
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

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePersonCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _contactsController.CreatePerson(createPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreatePersonCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreatePerson_AlreadyExists_ReturnsConflict()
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

        var expectedResult = new PersonDto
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


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePersonCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _contactsController.CreatePerson(createPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreatePersonCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreatePerson_ErrorDuringCreation()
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

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePersonCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _contactsController.CreatePerson(createPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreatePersonCommand>(), default), Times.Once);
    }
}
using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Api.Controllers;

namespace OMS.WMS.Company.Test.ControllerTests;

public partial class RetailerControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly RetailerController _retailerController;
    public RetailerControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _retailerController = new RetailerController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetRetailerProfiles_ReturnsOkResultWithListOfCompanies()
    {
        // Arrange
        string retailerId = "123";
        var retailers = new List<RetailerProfileDto>
        {
           new RetailerProfileDto { RetailerId = retailerId, RetailerStatusId = 2, A3Frame = 3, CompanyId = Guid.NewGuid(), AgeComplianceSticker = 2, CommissionClass = "S234" }
        };

        var expectedResponse = OMSResponse.SuccessResponse(retailers);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllRetailerProfilesQuery>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(retailers));

        // Act        
        var result = await _retailerController.GetAllRetailerProfiles(It.IsAny<GetRetailerFilter>(), It.IsAny<int>(), It.IsAny<int>());

        // Assert
        Assert.NotNull(result);
        var okObjectResult = Assert.IsType<ObjectResult>(result);
        var retailersResult = Assert.IsType<List<RetailerProfileDto>>(okObjectResult.Value);
        Assert.Equal(expectedResponse.ResponseData, retailersResult);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllRetailerProfilesQuery>(), default), Times.Once);
    }     

    [Fact]
    public async Task GetCompanies_Returns_EmptyList()
    {
        // Arrange
        var emptyList = new List<RetailerProfileDto>();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllRetailerProfilesQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(emptyList));

        // Act
        var result = await _retailerController.GetAllRetailerProfiles(It.IsAny<GetRetailerFilter>(), It.IsAny<int>(), It.IsAny<int>());

        // Assert
        var okResult = Assert.IsType<ObjectResult>(result);
        var retailersResult = Assert.IsAssignableFrom<IEnumerable<RetailerProfileDto>>(okResult.Value);
        Assert.Empty(retailersResult);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllRetailerProfilesQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetRetailerByRetailerId_Should_Return_OkResult_With_Company()
    {
        // Arrange
        var retailerId = "RET12THS";
        var retailer = new RetailerProfileDto { RetailerStatusId = 2, A3Frame = 3, CompanyId = Guid.NewGuid(), AgeComplianceSticker = 2, CommissionClass = "S234"};
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRetailerByRetailerIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.SuccessResponse(retailer));

        // Act
        var result = await _retailerController.GetRetailerByRetailerId(retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(retailer, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetRetailerByRetailerIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetRetailerByRetailerId_Should_Return_NotFoundResult_When_Company_NotFound()
    {
        // Arrange
        var retailerId = "RET12THS";
        RetailerProfileDto retailer = null;
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRetailerByRetailerIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(retailer));

        // Act
        var result = await _retailerController.GetRetailerByRetailerId(retailerId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetRetailerByRetailerIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetRetailerById_Should_Return_OkResult_With_Company()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var retailer = new RetailerProfileDto { A3Frame = 3, CompanyId = Guid.NewGuid(), AgeComplianceSticker = 2, CommissionClass = "S234" };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRetailerByIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.SuccessResponse(retailer));

        // Act
        var result = await _retailerController.GetRetailerById(retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(retailer, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetRetailerByIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetRetailerById_Should_Return_NotFoundResult_When_Company_NotFound()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        RetailerProfileDto retailer = null;
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetRetailerByIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(retailer));

        // Act
        var result = await _retailerController.GetRetailerById(retailerId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetRetailerByIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateRetailer_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createRetailerRequest = new CreateRetailerProfileRequest
        {
            A3Frame = 3,
            AgeComplianceSticker = 2, 
            CommissionClass = "S234",
            CompanyId = companyId,
        };

        var expectedResult = new RetailerProfileDto
        {              
            Id = Guid.NewGuid(),
             A3Frame = 3,
            CompanyId = companyId,
            AgeComplianceSticker = 2,
            CommissionClass = "S234"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateRetailerCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateRetailer(createRetailerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateRetailerCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateRetailer_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createRetailerRequest = new CreateRetailerProfileRequest
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClass = "S234",
            CompanyId = companyId
        };

        var expectedResult = new RetailerProfileDto
        {
            Id = Guid.NewGuid(),
            A3Frame = 3,
            CompanyId = companyId,
            AgeComplianceSticker = 2,
            CommissionClass = "S234"
        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateRetailerCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateRetailer(createRetailerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateRetailerCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateRetailer_ErrorDuringCreation()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createRetailerRequest = new CreateRetailerProfileRequest
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClass = "S234",
            CompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateRetailerCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _retailerController.CreateRetailer(createRetailerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateRetailerCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateTeller_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createTellerRequest = new CreateTellerRequest
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            IsSST = false,
            TellerNumber = "GHS1233",
            TellerType = "ClAS12",
            TemplateName = "Ind",
            RetailerId = companyId
        };

        var expectedResult = new RetailerTellerDto
        {
            Id = Guid.NewGuid(),
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            IsSST = false,
            TellerNumber = "GHS1233",
            TellerType = "ClAS12",
            TemplateName = "Ind",
            CompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTellerCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateTeller(createTellerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTellerCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateTeller_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createTellerRequest = new CreateTellerRequest
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            IsSST = false,
            TellerNumber = "GHS1233",
            TellerType = "ClAS12",
            TemplateName = "Ind",
            RetailerId = companyId
        };

        var expectedResult = new RetailerTellerDto
        {
            Id = Guid.NewGuid(),
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            IsSST = false,
            TellerNumber = "GHS1233",
            TellerType = "ClAS12",
            TemplateName = "Ind",
            CompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTellerCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateTeller(createTellerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTellerCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateTeller_ErrorDuringCreation()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var createTellerRequest = new CreateTellerRequest
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            IsSST = false,
            TellerNumber = "GHS1233",
            TellerType = "ClAS12",
            TemplateName = "Ind",
            RetailerId = retailerId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTellerCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _retailerController.CreateTeller(createTellerRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTellerCommand>(), default), Times.Once);
    }
}
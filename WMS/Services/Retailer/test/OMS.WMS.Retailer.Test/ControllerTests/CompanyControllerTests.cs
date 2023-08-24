using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Retailer.Test.ControllerTests;

public partial class CompanyControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly CompanyController _companyController;

    public CompanyControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _companyController = new CompanyController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetCompanies_ReturnsOkResultWithListOfCompanies()
    {
        // Arrange
        var companies = new List<CompanyDto>
        {
           new CompanyDto { CKRegNo = "12345TY", BBBEEAffidavit = "GenerateTest", BillToParentCompanyId = Guid.NewGuid() }
        };
       

        var expectedResponse = OMSResponse.SuccessResponse(companies);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(companies));

        // Act
        var result = await _companyController.GetCompanies(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<GetCompanyFilter>());

        // Assert
        Assert.NotNull(result);
        var okObjectResult = Assert.IsType<ObjectResult>(result);
        var companiesResult = Assert.IsType<List<CompanyDto>>(okObjectResult.Value);
        Assert.Equal(expectedResponse.ResponseData, companiesResult);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCompanies_Returns_NotFound_When_NullResult()
    {
        // Arrange
        List<CompanyDto> companiesList = null;
      
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default))
            .ReturnsAsync(OMSResponse.CustomExistsResponse(companiesList));

        // Act
        var result = await _companyController.GetCompanies(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<GetCompanyFilter>());

        // Assert
        var noContentResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(404, noContentResult.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCompanies_Returns_EmptyList()
    {
        // Arrange
            var emptyList = new List<CompanyDto>();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(emptyList));

        // Act
        var result = await _companyController.GetCompanies(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<GetCompanyFilter>());

        // Assert
        var okResult = Assert.IsType<ObjectResult>(result);
        var responseCompanies = Assert.IsAssignableFrom<IEnumerable<CompanyDto>>(okResult.Value);
        Assert.Empty(responseCompanies);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCompanyById_Should_Return_OkResult_With_Company()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var company = new CompanyDto { Id = companyId, CKRegNo = "12345TY", BBBEEAffidavit = "GenerateTest", BillToParentCompanyId = Guid.NewGuid() };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetCompanyByIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.SuccessResponse(company));

        // Act
        var result = await _companyController.GetCompanyById(companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(company, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCompanyByIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCompanyById_Should_Return_NotFoundResult_When_Company_NotFound()
    {
        // Arrange    
        var companyId = Guid.NewGuid();
        CompanyDto company = null;
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetCompanyByIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(company));        
       
        // Act
        var result = await _companyController.GetCompanyById(companyId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCompanyByIdQuery>(), default), Times.Once);
    }
    
    [Fact]
    public async Task GetCompanyByRegistrationId_Should_Return_OkResult_With_Company()
    {
        // Arrange
        var companyId = "Comp12THS";
        var company = new CompanyDto { Id = Guid.NewGuid(), CKRegNo = "12345TY", BBBEEAffidavit = "GenerateTest", BillToParentCompanyId = Guid.NewGuid() };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetCompanyByRegistrationIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.SuccessResponse(company));

        // Act
        var result = await _companyController.GetCompanyByRegistrationId(companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(company, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCompanyByRegistrationIdQuery>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCompanyByRegistrationId_Should_Return_NotFoundResult_When_Company_NotFound()
    {
        // Arrange
        var companyId = "Comp12THS";
        CompanyDto company = null;
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetCompanyByRegistrationIdQuery>(), default))
                    .ReturnsAsync(OMSResponse.CustomExistsResponse(company));

        // Act
        var result = await _companyController.GetCompanyByRegistrationId(companyId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCompanyByRegistrationIdQuery>(), default), Times.Once);
    }
    
    [Fact]
    public async Task CreateCompany_Successful()
    {
        // Arrange
        var createCompanyRequest = new CreateCompanyRequest
        {
             TradingAs = "SovTech-Africa",
             CKRegNo = "TSY12SOV",
             IsVatRegistered = true,
             VatRegNumber = "TINSED12342"
        };

        var expectedResult = new CompanyDto
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid()
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompany(createCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompany_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var createCompanyRequest = new CreateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342"
        };

        var expectedResult = new CompanyDto
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid()
        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));
        
        // Act
        var result = await _companyController.CreateCompany(createCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompany_ErrorDuringCreation()
    {
        // Arrange
        var createCompanyRequest = new CreateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _companyController.CreateCompany(createCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyCommand>(), default), Times.Once);
    }                 
}
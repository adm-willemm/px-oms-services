using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities;
namespace OMS.WMS.Company.Test.ControllerTests;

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
        var companies = new List<BuildingBlocks.Domain.Entities.Company>
        {
           new BuildingBlocks.Domain.Entities.Company { CKRegNo = "12345TY", BBBEEAffidavit = true, BillToParentCompanyId = Guid.NewGuid() }
        };
       

        var expectedResponse = OMSResponse.SuccessResponse(companies);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllCompaniesQuery>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(companies));

        // Act
        var result = await _companyController.GetCompanies(It.IsAny<GetCompanyFilter>(),It.IsAny<int>(), It.IsAny<int>());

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
        var result = await _companyController.GetCompanies(It.IsAny<GetCompanyFilter>(), It.IsAny<int>(), It.IsAny<int>());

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
        var result = await _companyController.GetCompanies(It.IsAny<GetCompanyFilter>(), It.IsAny<int>(), It.IsAny<int>());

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
        var company = new BuildingBlocks.Domain.Entities.Company { Id = companyId, CKRegNo = "12345TY", BBBEEAffidavit = true, BillToParentCompanyId = Guid.NewGuid() };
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
        var company = new BuildingBlocks.Domain.Entities.Company { Id = Guid.NewGuid(), CKRegNo = "12345TY", BBBEEAffidavit = true, BillToParentCompanyId = Guid.NewGuid() };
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


    [Fact]
    public async Task GetCompanyById_Should_Not_Return_An_Error_When_NestedObjects_Are_Null()
    {
        // Arrange
        var companyId = new  Guid("05f8753e-f36b-1410-86c6-009f302a92a7");

        // Mock the API call and return a response with a retailer object
        // Arrange

        // Act
        OMSResponse response = new OMSResponse
        {
            Status = true,
            ResponseData = new CompanyDto
            {
                ParentCompanyId = null,
                Supplier = null,
                RetailerProfile = null,
                Courier = null,
                BillToParentCompanyId = null,
                CompanyTypeId = 5,
                CKRegNo = "1991/006805/07",
                Code = "G",
                CompanyName = "GAME STORES PTY LTD",
                TradingAs = "GAME CENTURION",
                RegionId = new Guid("a6c9433e-f36b-1410-86c6-009f302a92a7"),
                RouteId = 5,
                RefCompanyId = "",
                BusinessCategory = "corporate",
                IsVatRegistered = true,
                VatRegNumber = "4300119155",
                TaxName = "",
                MerchantId = "",
                HeadOfficeCompId = null,
                SequenceNumber = "G\\GAME - CENTERION",
                LibraryDir = "1",
                BBBEECertificate = false,
                BBBEEAffidavit = false,
                BBBEECertificateLevel = 0,
                BBBEEAffidavitLevel = 0,
                BBBEECertificateDate = null,
                BBBEECertificateExpiryDate = null,
                BBBEEAffidavitDate = null,
                BBBEEAffidavitExpiryDate = null,
                EvoClientId = "",
                EvoIntegrated = "corporate",
                mig_comp_id = 0,
                IsExported = false,
            }, 
            ResponseCode = ApiStatusConstants.OK
         };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetCompanyByIdQuery>(), default))
          .ReturnsAsync(response);

        var responseData = await _companyController.GetCompanyById(companyId) as ObjectResult;
        var result = responseData.Value as CompanyDto;

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, responseData.StatusCode);
        //var companyResponse = result.ResponseData as CompanyDto;
       /// Assert.NotNull(companyResponse);
       // // Assert retailer properties in companyResponse
   
    }   

}



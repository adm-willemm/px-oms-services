using OMS.WMS.Data;
using OMS.WMS.Company.Service;
using Mapster;
using BuildingBlocks.Domain.Models;
using Moq;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Company.Test.ServiceTests;

public class RetailerServiceTests
{
    private readonly Mock<IRepositoryService<RetailerProfile>> _repositoryMock;
    private readonly Mock<IRepositoryService<RetailerTeller>> _repositoryTellerMock;
    private readonly Mock<IRepositoryService<RetailerTerminal>> _repositoryTerminalMock;
    private readonly Mock<IRepositoryService<RetailerStatus>> _repositoryStatusMock;
    private readonly Mock<IRepositoryService<ITCRiskType>> _repositoryITCRiskType;
    private readonly Mock<IRepositoryService<OnlineType>> _repositoryOnlineTypeMock;
    private readonly Mock<IRepositoryService<CashingType>> _repositoryCashingTypeMock;
    private readonly Mock<IRepositoryService<CompanyDeltaSynch>> _companyDeltaServiceInter;
    private readonly ICompanyDeltaService _companyDeltaService;
    private readonly IRetailerService _retailerService;
    private readonly Mock<OMSWMSDbContext> _contextMock;
    private readonly Mock<IRepositoryService<RetailerProfileAudit>> _repositoryAuditService;

    public RetailerServiceTests()
    {
        _repositoryMock = new Mock<IRepositoryService<RetailerProfile>>();
        _repositoryTellerMock = new Mock<IRepositoryService<RetailerTeller>>();
        _repositoryTerminalMock = new Mock<IRepositoryService<RetailerTerminal>>();
        _repositoryStatusMock = new Mock<IRepositoryService<RetailerStatus>>();
        _repositoryITCRiskType = new Mock<IRepositoryService<ITCRiskType>>();
        _companyDeltaService = new CompanyDeltaService(_contextMock.Object, _companyDeltaServiceInter.Object);
        _contextMock = new Mock<OMSWMSDbContext>();
        _repositoryAuditService = new Mock<IRepositoryService<RetailerProfileAudit>>();
    _retailerService = new RetailerService(
                                _repositoryMock.Object, 
                                _repositoryTellerMock.Object, 
                                _repositoryTerminalMock.Object, 
                                _contextMock.Object,
                                _repositoryStatusMock.Object, 
                                _repositoryITCRiskType.Object, 
                                _repositoryOnlineTypeMock.Object, 
                                _repositoryCashingTypeMock.Object, 
                                _companyDeltaService,
                                _repositoryAuditService.Object);
    }

    [Fact]
    public async Task GetRetailerByRetailerId_Success()
    {
        // Arrange
        string retailerId = "123";
        var retailerProfile = new RetailerProfile { RetailerId = retailerId, RetailerStatusId = 2, A3Frame = 3, CompanyId = Guid.NewGuid(), AgeComplianceSticker = 2, CommissionClassId = 1 };

        //_repositoryMock.Setup(repo => repo.GetAsync(
        //                                    It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
        //                                    It.IsAny<Func<IQueryable<RetailerProfile>, IQueryable<RetailerProfile>>>(),
        //                                    It.IsAny<Expression<Func<RetailerProfile, object>>>()
        //                                ))
        //                            .ReturnsAsync(retailerProfile);
        _repositoryMock
                .Setup(repo => repo.GetSingleAsync(
                    It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<Func<IQueryable<RetailerProfile>, IQueryable<RetailerProfile>>>()
                ))
                .ReturnsAsync(retailerProfile);

        // Act
        var result = await _retailerService.GetRetailerProfileByRetailerId(retailerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(retailerId, result.RetailerId);
        Assert.Equal(retailerProfile, result);
    }

    [Fact]
    public async Task GetRetailerByRetailerId_NotFound()
    {
        // Arrange
        string retailerId = "456";
        _repositoryMock
                .Setup(repo => repo.GetSingleAsync(
                    It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<Func<IQueryable<RetailerProfile>, IQueryable<RetailerProfile>>>()
                ))
                .ReturnsAsync((RetailerProfile)null);

        // Act
        var result = await _retailerService.GetRetailerProfileByRetailerId(retailerId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetRetailerByRetailerId_ErrorResponse()
    {
        // Arrange
        string retailerId = "789";

        _repositoryMock.Setup(repo => repo
                        .GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(), 
                            It.IsAny<bool>(), default))
                        .ThrowsAsync(new Exception("Some error occurred"));

    // Act and Assert
    await Assert.ThrowsAsync<Exception>(async () => await _retailerService.GetRetailerProfileByRetailerId(retailerId));
    }

    [Fact]
    public async Task GetRetailerById_Success()
    {
        // Arrange
        string retailerId = "123";
        var id = Guid.NewGuid();
        var retailerProfile = new RetailerProfile { RetailerId = retailerId, RetailerStatusId = 2, A3Frame = 3, CompanyId = id, AgeComplianceSticker = 2, CommissionClassId = 1 };

        _repositoryMock.Setup(repo =>
                        repo.GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                            It.IsAny<bool>(),
                            It.IsAny<Func<IQueryable<RetailerProfile>, IQueryable<RetailerProfile>>>()))
                .ReturnsAsync((RetailerProfile)null);

        // Act
        var result = await _retailerService.GetRetailerProfileById(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.CompanyId);
        Assert.Equal(retailerProfile, result);
    }

    [Fact]
    public async Task GetRetailerById_NotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(repo => repo
                        .GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                            It.IsAny<bool>(), default))
            .ReturnsAsync((RetailerProfile)null);

        // Act
        var result = await _retailerService.GetRetailerProfileById(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetRetailerById_ErrorResponse()
    {
        // Arrange
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(repo => repo
                        .GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                            It.IsAny<bool>(), default))
            .ThrowsAsync(new Exception("Some error occurred"));

        // Act and Assert
        await Assert.ThrowsAsync<Exception>(async () => await _retailerService.GetRetailerProfileById(id));
    }

    [Fact]
    public async Task GetTellerByTellerNumber_Should_Return_Success()
    {
        // Arrange
        var tellerNumber = "12345";
        var expectedTeller = new RetailerTeller
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            TellerSSTId = (int)TellerSSTEnum.Teller,            
            TellerNumber = tellerNumber,
            TellerTypeId = 1,
            TemplateId = 3,
            CompanyId = Guid.NewGuid()
        };

        _repositoryTellerMock.Setup(repo =>
                    repo.GetSingleAsync(
                        It.IsAny<Expression<Func<RetailerTeller, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<Func<IQueryable<RetailerTeller>, IQueryable<RetailerTeller>>>()))
            .ReturnsAsync((RetailerTeller)null);

        // Act
        var result = await _retailerService.GetRetailerTellerByTellerNumber(tellerNumber);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedTeller, result);
    }

    [Fact]
    public async Task GetTellerByTellerNumber_Should_Return_NotFound()
    {
        // Arrange
        var tellerNumber = "234";

        _repositoryTellerMock.Setup(repo =>
                    repo.GetSingleAsync(
                        It.IsAny<Expression<Func<RetailerTeller, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<Func<IQueryable<RetailerTeller>, IQueryable<RetailerTeller>>?>()))
            .ReturnsAsync((RetailerTeller)null);

        //Act
        var result = await _retailerService.GetRetailerTellerByTellerNumber(tellerNumber);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTellerByTellerNumber_Should_Return_ErrorResponse_On_Exception()
    {
        // Arrange
        var tellerNumber = "12345";

        _repositoryMock
            .Setup(repo => repo
                        .GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                            It.IsAny<bool>(), default))
            .ThrowsAsync(new Exception("Some error occurred"));

        // Act and Assert
        await Assert.ThrowsAsync<Exception>(async () => await _retailerService.GetRetailerTellerByTellerNumber(tellerNumber));
    }

    [Fact]
    public async Task GetTerminalByTerminalNumber_Success()
    {
        // Arrange
        string terminalNumber = "TER-ER2344";
        var terminalResponse = new RetailerTerminal { TerminalNumber = terminalNumber,
            TemplateId = 2,
            FinancialClassId = 1,
            ActivationDate = DateTime.Now,
            CommissionClassId = 1,
            RetailerTellerId = Guid.NewGuid(),
            TerminalTypeId = 3,
            CompanyId = Guid.NewGuid()
        };

        _repositoryTerminalMock.Setup(repo =>
                    repo.GetSingleAsync(
                        It.IsAny<Expression<Func<RetailerTerminal, bool>>>(),
                        It.IsAny<bool>(),
                        It.IsAny<Func<IQueryable<RetailerTerminal>, IQueryable<RetailerTerminal>>>()))
            .ReturnsAsync((RetailerTerminal)null);

        // Act
        var result = await _retailerService.GetRetailerTerminalByTerminalNumber(terminalNumber);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(terminalNumber, result.TerminalNumber);
        Assert.Equal(terminalResponse, result);
    }

    [Fact]
    public async Task GetTerminalByTerminalNumber_NotFound()
    {
        // Arrange
        string terminalNumber = "TER-ER2344";
        RetailerTerminal terminalMock = null; // Terminal not found

        _repositoryTerminalMock.Setup(repo =>
                        repo.GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerTerminal, bool>>>(),
                            It.IsAny<bool>(),
                            It.IsAny<Func<IQueryable<RetailerTerminal>, IQueryable<RetailerTerminal>>>()))
                .ReturnsAsync(terminalMock);

        // Act
        var result = await _retailerService.GetRetailerTerminalByTerminalNumber(terminalNumber);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetTerminalByTerminalNumber_Error()
    {
        // Arrange
        string terminalNumber = "TER-ER2344";

        _repositoryMock
            .Setup(repo => repo
                        .GetSingleAsync(
                            It.IsAny<Expression<Func<RetailerProfile, bool>>>(),
                            It.IsAny<bool>(), default))
            .ThrowsAsync(new Exception("Error retrieving terminal"));

        // Act and Assert
        await Assert.ThrowsAsync<Exception>(async () => await _retailerService.GetRetailerTerminalByTerminalNumber(terminalNumber));
    }

    [Fact]
    public async Task CreateRetailerProfile_Success()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var request = new RetailerProfile
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClassId = 1,
            CompanyId = companyId
        };

        var expectedRetailerProfile = new RetailerProfile
        {
            A3Frame = 3,
            CompanyId = companyId,
            AgeComplianceSticker = 2,
            CommissionClassId = 1
        };
        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<RetailerProfile>(), default))
            .ReturnsAsync(expectedRetailerProfile);

        // Act
        var result = await _retailerService.CreateRetailerProfile(request);

        // Assert
        Assert.Equal(expectedRetailerProfile, result);
    }

    [Fact]
    public async Task CreateRetailerProfile_ErrorResponse()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var request = new RetailerProfile
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClassId = 1,
            CompanyId = companyId
        };
        
        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<RetailerProfile>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _retailerService.CreateRetailerProfile(request));
    }

    [Fact]
    public async Task CreateTeller_Success()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var createTellerRequest = new RetailerTeller
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            TellerSSTId = (int)TellerSSTEnum.Teller,
            TellerNumber = "GHS1233",
            TellerTypeId = 1,
            TemplateId = 3
        };

        var expectedResult = new RetailerTeller
        {
            Id = Guid.NewGuid(),
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            TellerSSTId = (int)TellerSSTEnum.Teller,
            TellerNumber = "GHS1233",
            TellerTypeId = 1,
            TemplateId = 3,
            CompanyId = companyId
        };

        _repositoryTellerMock
           .Setup(repo => repo.InsertAsync(It.IsAny<RetailerTeller>(), default))
            .ReturnsAsync(expectedResult);
  
        // Act
        var result = await _retailerService.CreateRetailerTeller(createTellerRequest);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task CreateTeller_Error()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var createTellerRequest = new RetailerTeller
        {
            DefaultLangCode = "en",
            FinancialClass = "12SD",
            TellerSSTId = (int)TellerSSTEnum.Teller,
            TellerNumber = "GHS1233",
            TellerTypeId = 1,
            TemplateId = 3
        };

        _repositoryTellerMock
            .Setup(repo => repo.InsertAsync(It.IsAny<RetailerTeller>(), default))
            .ThrowsAsync(new Exception("Failed to insert retailer teller."));      

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _retailerService.CreateRetailerTeller(createTellerRequest));
    }

    [Fact]
    public async Task CreateTerminal_SuccessResponse()
    {
        // Arrange
        var activationDate = DateTime.Now;
        var retailerId = Guid.NewGuid();
        var tellerId = Guid.NewGuid();
        var createTerminalRequest = new RetailerTerminal
        {
            TemplateId = 2,
            FinancialClassId = 1,
            ActivationDate = activationDate,
            CommissionClassId = 1,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3,
             CompanyId = retailerId
        };

        var expectedResult = new RetailerTerminal
        {
            TemplateId = 2,
            FinancialClassId = 1,
            ActivationDate = activationDate,
            CommissionClassId = 1,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3,
            CompanyId = retailerId
        };

        _repositoryTerminalMock.Setup(repo => repo.InsertAsync(It.IsAny<RetailerTerminal>(), default))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _retailerService.CreateRetailerTerminal(createTerminalRequest.Adapt<RetailerTerminal>());

        // Assert
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task CreateTerminal_ErrorResponse()
    {
        // Arrange
        var activationDate = DateTime.Now;
        var retailerId = Guid.NewGuid();
        var tellerId = Guid.NewGuid();

        var createTerminalRequest = new RetailerTerminal
        {
            TemplateId = 2,
            FinancialClassId = 1,
            ActivationDate = activationDate,
            CommissionClassId = 1,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3,
            CompanyId = retailerId
        };

        _repositoryTerminalMock.Setup(repo => repo.InsertAsync(It.IsAny<RetailerTerminal>(), default))
          .ThrowsAsync(new Exception("Failed to insert retailer teller."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _retailerService.CreateRetailerTerminal(createTerminalRequest.Adapt<RetailerTerminal>()));
    }

    [Fact]
    public async Task UpdateRetailerProfile_Success()
    {
        // Arrange
        var retailerProfile = new RetailerProfile
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClassId = 1
        };

        _repositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<RetailerProfile>(), default)).ReturnsAsync(true);

        // Act
        var result = await _retailerService.UpdateRetailerProfile(retailerProfile);

        // Assert
        Assert.True(result); // Assuming that true indicates a successful update
    }

    [Fact]
    public async Task UpdateRetailerProfile_Mot_Successful()
    {
        // Arrange
        var retailerProfile = new RetailerProfile
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClassId = 1
        };

        _repositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<RetailerProfile>(), default)).ReturnsAsync(false);
       
        // Act
        var result = await _retailerService.UpdateRetailerProfile(retailerProfile);

        // Assert
        Assert.False(result); // Assuming that false indicates an error during update
    }

    [Fact]
    public async Task UpdateRetailerProfile_Error()
    {
        // Arrange
        var retailerProfile = new RetailerProfile
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClassId = 1
        };                 
        
        _repositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<RetailerProfile>(), default))
            .ThrowsAsync(new Exception("Failed to insert retailer teller."));
     
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _retailerService.UpdateRetailerProfile(retailerProfile));
    }
}
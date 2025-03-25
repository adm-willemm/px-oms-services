using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OMS.WMS.Email.Service.Core.Interfaces;

namespace OMS.WMS.CaseManagement.ServiceTests;

public class CrmCaseServiceTests
{
    private readonly Mock<Data.OMSWMSDbContext> _dbContext; 
    private readonly Mock<IRepositoryService<CRMCase>> _mockCaseRepository;
    private readonly Mock<IRepositoryService<CRMCaseAssignedToTeam>> _mockCaseAssignedToTeamRepository;
    private readonly Mock<IRepositoryService<CRMCaseAssignedToUser>> _mockCaseAssignedToUserRepository;
    private readonly Mock<IRepositoryService<CRMCaseStatusChange>> _mockCaseStatusChange;
    private readonly Mock<IRepositoryService<CRMCaseDocument>> _mockCaseDocumentRepository;
    private readonly Mock<IRepositoryService<Person>> _mockPersonRepository;
    private readonly CRMCaseService _crmCaseService;
    private readonly Mock<IEmailService> _emailService;
    private readonly Mock<IRepositoryService<CRMTeam>> _crmTeamRepository;
    private readonly Mock<IOptions<AppSettings>> _appSettingsConfig;
    private readonly Mock<IRepositoryService<JobCard>> _jobCardRepository;
    private readonly Mock<IRepositoryService<JobCardCaseDetail>> _jobCardCaseDetailRepository;
    private readonly Mock<IRepositoryService<JobCardStatusChange>> _jobCardStatusChangeRepository;

    public CrmCaseServiceTests()
    {
        _dbContext = new Mock<Data.OMSWMSDbContext>();
        _mockCaseRepository = new Mock<IRepositoryService<CRMCase>>();
        _mockCaseAssignedToTeamRepository = new Mock<IRepositoryService<CRMCaseAssignedToTeam>>();
        _mockCaseAssignedToUserRepository = new Mock<IRepositoryService<CRMCaseAssignedToUser>>();
        _mockCaseStatusChange = new Mock<IRepositoryService<CRMCaseStatusChange>>();
        _mockCaseDocumentRepository = new Mock<IRepositoryService<CRMCaseDocument>>();
        _mockPersonRepository = new Mock<IRepositoryService<Person>>();
        _crmTeamRepository = new Mock<IRepositoryService<CRMTeam>>();
        _appSettingsConfig = new Mock<IOptions<AppSettings>>();
        _jobCardRepository = new Mock<IRepositoryService<JobCard>>();
        _jobCardCaseDetailRepository = new Mock<IRepositoryService<JobCardCaseDetail>>();
        _jobCardStatusChangeRepository = new Mock<IRepositoryService<JobCardStatusChange>>();


        _crmCaseService = new CRMCaseService(_dbContext.Object,
            _mockCaseRepository.Object,
            _mockCaseAssignedToTeamRepository.Object,
            _mockCaseAssignedToUserRepository.Object,
            _mockCaseStatusChange.Object, _mockCaseDocumentRepository.Object,
            _mockPersonRepository.Object, _emailService.Object, _crmTeamRepository.Object, _appSettingsConfig.Object,
            _jobCardRepository.Object, _jobCardCaseDetailRepository.Object, _jobCardStatusChangeRepository.Object);
    }

    [Fact]
    public async Task CreateCaseAsync_ShouldReturnSpResponse()
    {
        _mockCaseRepository.Setup(repo => repo.CreateAsync(It.IsAny<CRMCase>()))
                           .ReturnsAsync(1);

        // Act
        var result = await _crmCaseService.CreateCaseAsync(new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task UpdateCaseAsync_ShouldReturnSpResponse()
    {
        _mockCaseRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCase>()))
                           .ReturnsAsync(true);

        // Act
        var result = await _crmCaseService.UpdateCaseAsync(new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task DeleteCaseAsync_ShouldReturnSpResponse()
    {
        _mockCaseRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCase>()))
                           .ReturnsAsync(true);

        // Act
        var result = await _crmCaseService.DeleteCaseAsync(new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task GetCaseByIdAsync_ShouldReturnCRMCase()
    {
        _mockCaseRepository.Setup(repo => repo.GetSingleAsync(It.IsAny<System.Linq.Expressions.Expression<Func<CRMCase, bool>>>(), It.IsAny<bool>(), default))
                           .ReturnsAsync(new CRMCase { /* mock your data here */ });

        // Act
        var result = await _crmCaseService.GetCaseByIdAsync(Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task AddCaseAssignedToTeamAsync_ShouldReturnSpResponse()
    {
        _mockCaseAssignedToTeamRepository.Setup(repo => repo.CreateAsync(It.IsAny<CRMCaseAssignedToTeam>()))
                                         .ReturnsAsync(1);

        // Act
        var result = await _crmCaseService.AddCaseAssignedToTeamAsync(new CRMCaseAssignedToTeam(), new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task UpdateCaseAssignedToTeamAsync_ShouldReturnSpResponse()
    {
        _mockCaseAssignedToTeamRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCaseAssignedToTeam>()))
                                         .ReturnsAsync(true);

        // Act
        var result = await _crmCaseService.UpdateCaseAssignedToTeamAsync(new CRMCaseAssignedToTeam(), new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task AddCaseAssignedToUserAsync_ShouldReturnSpResponse()
    {
        _mockCaseAssignedToUserRepository.Setup(repo => repo.CreateAsync(It.IsAny<CRMCaseAssignedToUser>()))
                                         .ReturnsAsync(1);

        // Act
        var result = await _crmCaseService.AddCaseAssignedToUserAsync(new CRMCaseAssignedToUser(), new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }

    [Fact]
    public async Task UpdateCaseAssignedToUserAsync_ShouldReturnSpResponse()
    {
        _mockCaseAssignedToUserRepository.Setup(repo => repo.UpdateEntityAsync(It.IsAny<CRMCaseAssignedToUser>()))
                                         .ReturnsAsync(true);

        // Act
        var result = await _crmCaseService.UpdateCaseAssignedToUserAsync(new CRMCaseAssignedToUser(), new CRMCase());

        // Assert
        Assert.NotNull(result);
        // Add more assertions based on your specific scenario
    }
}


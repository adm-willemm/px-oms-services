using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;
using OMS.WMS.Data;

namespace OMS.WMS.CaseManagement.Test.ServiceTests;

public class CrmTeamServiceTests
{
    private Mock<IMediator> _mediatorMock;
    private Mock<IRepositoryService<CRMTeam>> _crmTeamMock;
    private Mock<OMSWMSDbContext> _context;
    private CrmTeamService _crmTeamService;

    public CrmTeamServiceTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _context = new Mock<OMSWMSDbContext>();
        _crmTeamService = new CrmTeamService(_mediatorMock.Object, _crmTeamMock.Object, _context.Object);
    }

    [Fact]
    public async Task GetCrmTeamByRegionIdAsync_Should_ReturnCrmTeam()
    {
        // Arrange
        var regionId = Guid.NewGuid();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCrmTeamByRegionIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetCrmTeamByRegionIdAsync(regionId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetCrmTeamByRegionIdQuery>(c => c.RegionId == regionId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllCrmTeamAsync_Should_ReturnAllCrmTeams()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmTeamQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmTeamAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmTeamQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllCrmTeamMembersByTeamIdAsync_Should_ReturnAllCrmTeamMembers()
    {
        // Arrange
        var teamId = Guid.NewGuid();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmTeamMembersQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmTeamMembersByTeamIdAsync(teamId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetAllCrmTeamMembersQuery>(c => c.TeamId == teamId), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

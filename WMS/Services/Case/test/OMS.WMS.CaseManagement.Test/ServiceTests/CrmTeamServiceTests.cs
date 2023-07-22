using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;
using OMS.WMS.CaseManagement.Service.Service;

namespace OMS.WMS.CaseManagement.Test.ServiceTests;

public class CrmTeamServiceTests
{
    private Mock<IMediator> _mediatorMock;
    private CrmTeamService _crmTeamService;

    public CrmTeamServiceTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _crmTeamService = new CrmTeamService(_mediatorMock.Object);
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
    public async Task GetAllCrmUsersByCompanyIdAsync_Should_ReturnAllCrmUsers()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmUsersByCompanyIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmUsersByCompanyIdAsync(companyId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetAllCrmUsersByCompanyIdQuery>(c => c.CompanyId == companyId), It.IsAny<CancellationToken>()),
            Times.Once);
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

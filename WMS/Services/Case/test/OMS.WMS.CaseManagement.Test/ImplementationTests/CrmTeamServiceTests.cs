using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.CaseManagement.Api.Implementation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

namespace OMS.WMS.CaseManagement.Test.ImplementationTests;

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
            .Setup(m => m.Send(It.IsAny<GetCrmTeamByRegionIdCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetCrmTeamByRegionIdAsync(regionId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetCrmTeamByRegionIdCommand>(c => c.RegionId == regionId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllCrmTeamAsync_Should_ReturnAllCrmTeams()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmTeamCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmTeamAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmTeamCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllCrmUsersByCompanyIdAsync_Should_ReturnAllCrmUsers()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmUsersByCompanyIdCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmUsersByCompanyIdAsync(companyId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetAllCrmUsersByCompanyIdCommand>(c => c.CompanyId == companyId), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllCrmTeamMembersByTeamIdAsync_Should_ReturnAllCrmTeamMembers()
    {
        // Arrange
        var teamId = Guid.NewGuid();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmTeamMembersCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmTeamService.GetAllCrmTeamMembersByTeamIdAsync(teamId);
         
        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetAllCrmTeamMembersCommand>(c => c.TeamId == teamId), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

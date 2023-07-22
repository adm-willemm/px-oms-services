using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;
using OMS.WMS.CaseManagement.Service.Service;

namespace OMS.WMS.CaseManagement.Test.ServiceTests;

public class CrmAddOnsServiceTests
{
    private Mock<IMediator> _mediatorMock;
    private CrmAddOnsService _crmAddOnsService;

    public CrmAddOnsServiceTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _crmAddOnsService = new CrmAddOnsService(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAllServiceTypesAsync_Should_ReturnAllServiceTypes()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmServiceTypesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmAddOnsService.GetAllServiceTypesAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmServiceTypesQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllRequestTypesAsync_Should_ReturnAllRequestTypes()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmRequestTypesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmAddOnsService.GetAllRequestTypesAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmRequestTypesQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllCaseCategoriesAsync_Should_ReturnAllCaseCategories()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmCaseCategoriesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmAddOnsService.GetAllCaseCategoriesAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmCaseCategoriesQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAllCaseStatusesAsync_Should_ReturnAllCaseStatuses()
    {
        // Arrange
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmCaseStatusesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmAddOnsService.GetAllCaseStatusesAsync();

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetAllCrmCaseStatusesQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

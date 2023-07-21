using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.CaseManagement.Api.Implementation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses;

namespace OMS.WMS.CaseManagement.Test.ImplementationTests;

public class CaseManagementServiceTests
{
    private Mock<IMediator> _mediatorMock;
    private CaseManagementService _caseManagementService;

    public CaseManagementServiceTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _caseManagementService = new CaseManagementService(_mediatorMock.Object);
    }

    [Fact]
    public async Task CreateCaseDetailsAsync_Should_ReturnOMSResponse()
    {
        // Arrange
        var inputModel = new CreateCaseDetailsInputModel();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<CreateCaseDetailsCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.CreateCaseDetailsAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCaseDetailsCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateCaseDetailsAsync_Should_ReturnOMSResponse()
    {
        // Arrange
        var inputModel = new UpdateCaseDetailsInputModel();
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<UpdateCaseDetailsCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.UpdateCaseDetailsAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCaseDetailsCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCasesByFilterAsync_Should_ReturnCrmOutputPaginatedData()
    {
        // Arrange
        var inputModel = new GetCaseByFiltersInputModel();
        var expectedResponse = new CrmOutputPaginatedData();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCasesFilterCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.GetCasesByFilterAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCasesFilterCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCaseByIdAsync_Should_ReturnOMSResponse()
    {
        // Arrange
        var caseId = "some_case_id";
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCaseByIdCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.GetCaseByIdAsync(caseId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCaseByIdCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}

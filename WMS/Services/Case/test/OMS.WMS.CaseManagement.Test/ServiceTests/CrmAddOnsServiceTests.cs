//using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmAddOns;

//namespace OMS.WMS.CaseManagement.Test.ServiceTests;

//public class CrmAddOnsServiceTests
//{
//    private readonly Mock<IMediator> _mediatorMock;
//    private readonly CrmAddOnsService _crmAddOnsService;

//    public CrmAddOnsServiceTests()
//    {
//        _mediatorMock = new Mock<IMediator>();
//        _crmAddOnsService = new CrmAddOnsService(_mediatorMock.Object);
//    }

//    [Fact]
//    public async Task GetAllCaseAreaAsync_Should_ReturnAlCaseAreas()
//    {
//        // Arrange
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCaseAreaQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act
//        var result = await _crmAddOnsService.GetAllCaseAreaAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCaseAreaQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }

//    [Fact]
//    public async Task GetAllCaseSourceAsync_Should_ReturnAllCaseSources()
//    {
//        // Arrange 
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCaseSourceQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act
//        var result = await _crmAddOnsService.GetAllCaseSourceAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCaseSourceQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }

//    [Fact]
//    public async Task GetAllCasePriorityAsync_Should_ReturnAllCasePriorities()
//    {
//        // Arrange
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCasePriorityQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act
//        var result = await _crmAddOnsService.GetAllCasePriorityAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCasePriorityQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }

//    [Fact]
//    public async Task GetAllCaseTypeAsync_Should_ReturnAllCaseTypes()
//    {
//        // Arrange
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCaseTypeQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act
//        var result = await _crmAddOnsService.GetAllCaseTypeAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCaseTypeQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }

//    [Fact]
//    public async Task GetAllCaseProblemTypeAsync_Should_ReturnAllCaseProblemTypes()
//    {
//        // Arrange
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCaseProblemTypeQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act 
//        var result = await _crmAddOnsService.GetAllCaseProblemTypeAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCaseProblemTypeQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }

//    [Fact]
//    public async Task GetAllCaseSolutionTypeAsync_Should_ReturnAllCaseSolutionTypes()
//    {
//        // Arrange
//        var expectedResponse = new OMSResponse();

//        _mediatorMock
//            .Setup(m => m.Send(It.IsAny<GetCrmCaseSolutionTypeQuery>(), It.IsAny<CancellationToken>()))
//            .ReturnsAsync(expectedResponse);

//        // Act 
//        var result = await _crmAddOnsService.GetAllCaseSolutionTypeAsync();

//        // Assert
//        Assert.Equal(expectedResponse, result);
//        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCrmCaseSolutionTypeQuery>(), It.IsAny<CancellationToken>()), Times.Once);
//    }
//}

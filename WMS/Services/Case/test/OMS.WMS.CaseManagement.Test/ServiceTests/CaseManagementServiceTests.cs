namespace OMS.WMS.CaseManagement.ServiceTests;

public class CaseManagementServiceTests
{
    private readonly Mock<IMediator> _mediatorMock;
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
    public async Task DeleteCaseAsync_Should_ReturnSuccessOMSResponse()
    {
        // Arrange
        var inputModel = new DeleteCaseInputModel();
        var expectedResponse = OMSResponse.DeleteResponse(new SpResponse { Success = true });

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DeleteCaseCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.DeleteCaseAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse.Status, result.Status);
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<DeleteCaseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCasesByFilterAsync_Should_ReturnCrmOutputPaginatedData()
    {
        // Arrange
        var inputModel = new GetCaseByFiltersInputModel();
        var expectedResponse = new OMSResponse { ResponseData = new CrmOutputPaginatedData() };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCasesFilterQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.GetCasesByFilterAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCasesFilterQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCaseByIdAsync_Should_ReturnOMSResponse()
    {
        // Arrange
        var caseId = "some_case_id";
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCaseByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.GetCaseByIdAsync(caseId);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCaseByIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCaseNoteByIdAsync_Should_ReturnSuccessOMSResponse()
    {
        // Arrange
        var noteId = Guid.NewGuid(); 
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCaseNoteByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act 
        var result = await _caseManagementService.GetCaseNoteByIdAsync(noteId);

        // Assert
        Assert.Equal(expectedResponse, result); 
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCaseNoteByIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetCaseByIdAsync_Should_ReturnSuccessOMSResponse()
    {
        // Arrange
        var caseId = Guid.NewGuid(); 
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCaseNotesByCaseIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act 
        var result = await _caseManagementService.GetCaseNotesByCaseIdAsync(caseId); 

        // Assert 
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<GetCaseNotesByCaseIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AssignCaseAsync_Should_ReturnSuccess()  
    {
        // Arrange
        var inputModel = new AssignCaseInputModel();  
        var expectedResponse = OMSResponse.UpdateResponse(new SpResponse { Success = true });

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AssignCaseCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.AssignCaseAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse.Status, result.Status);
        Assert.Equal(expectedResponse, result); 
        _mediatorMock.Verify(m => m.Send(It.IsAny<AssignCaseCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddCaseNoteAsync_Should_ReturnCreatedResultOMSResponse()  
    {
        // Arrange
        var inputModel = new AddCaseNoteInputModel();
        var expectedResponse = OMSResponse.CreateResponse(new SpResponse { Success = true });

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<AddCaseNoteCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.AddCaseNoteAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse.Status, result.Status);
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<AddCaseNoteCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact] 
    public async Task UpdateCaseNoteAsync_Should_ReturnOKResultOMSResponse() 
    {
        // Arrange
        var inputModel = new UpdateCaseNoteInputModel();
        var expectedResponse = OMSResponse.UpdateResponse(new SpResponse { Success = true });

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<UpdateCaseNoteCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.UpdateCaseNoteAsync(inputModel);  

        // Assert
        Assert.Equal(expectedResponse.Status, result.Status);
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCaseNoteCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteCaseNoteAsync_Should_ReturnSuccessOMSResponse() 
    {
        // Arrange
        var inputModel = new DeleteCaseNoteInputModel();
        var expectedResponse = OMSResponse.DeleteResponse(new SpResponse { Success = true });
         
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DeleteCaseNoteCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _caseManagementService.DeleteCaseNoteAsync(inputModel);

        // Assert
        Assert.Equal(expectedResponse.Status, result.Status);
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(m => m.Send(It.IsAny<DeleteCaseNoteCommand>(), It.IsAny<CancellationToken>()), Times.Once); 
    }
}
 
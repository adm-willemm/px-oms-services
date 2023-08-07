using BuildingBlocks.Domain.Constants;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CaseNoteControllerTests
    { 
        private readonly CaseNoteController _controller;
        private readonly Mock<ICaseManagementService> _caseManagementServiceMock;

        public CaseNoteControllerTests()
        {
            _caseManagementServiceMock = new Mock<ICaseManagementService>();
            _controller = new CaseNoteController(_caseManagementServiceMock.Object);
        }

        [Fact]
        public async Task AddCaseNote_ValidRequest_Returns201Created() 
        {
            // Arrange
            var request = new AddCaseNoteDto { };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = ApiStatusConstants.Created, 
            };

            _caseManagementServiceMock.Setup(service => service.AddCaseNoteAsync(It.IsAny<AddCaseNoteInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.AddCaseNote(request);

            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }

        [Fact]
        public async Task UpdateCaseNote_ValidRequest_Returns201Created()
        {
            // Arrange
            var request = new UpdateCaseNoteDto { };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = ApiStatusConstants.OK,
            };

            _caseManagementServiceMock.Setup(service => service.UpdateCaseNoteAsync(It.IsAny<UpdateCaseNoteInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.UpdateCaseNote(request);
             
            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }

        [Fact]
        public async Task DeleteCaseNote_ValidRequest_Returns200OK()   
        {
            // Arrange
            var request = new DeleteCaseNoteDto { };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = ApiStatusConstants.OK,
            };

            _caseManagementServiceMock.Setup(service => service.DeleteCaseNoteAsync(It.IsAny<DeleteCaseNoteInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.DeleteCaseNote(request); 

            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }


        [Fact]
        public async Task GetCaseNoteById_WhenValidNoteId_ReturnsSuccessResultWithResponseData()
        {
            // Arrange 
            var id = Guid.NewGuid();

            var response = new OMSResponse
            {
                ResponseData = new CrmCaseNoteOutputModel
                {
                }
            }; 

            _caseManagementServiceMock.Setup(mock => mock.GetCaseNoteByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetCaseNoteById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetCaseNotesByCaseId_WhenValidCaseId_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var caseId = Guid.NewGuid(); 

            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseNoteOutputModel> 
                {
                    new CrmCaseNoteOutputModel {}
                }
            };

            _caseManagementServiceMock.Setup(mock => mock.GetCaseNotesByCaseIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetCaseNotesByCaseId(caseId); 

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

    }
}

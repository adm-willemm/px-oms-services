using BuildingBlocks.Domain.Constants;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CaseControllerTests
    {
        private readonly CaseController _controller;
        private readonly Mock<ICaseManagementService> _caseManagementServiceMock;

        public CaseControllerTests()
        {
            _caseManagementServiceMock = new Mock<ICaseManagementService>();
            _controller = new CaseController(_caseManagementServiceMock.Object);
        }

        [Fact]
        public async Task GetCRMCasesByFilters_ValidRequest_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var request = new GetCaseByFiltersInputModel();
            var data = new OMSResponse
            {
                ResponseData = new CrmOutputPaginatedData
                {
                    TotalCases = 1,
                    CrmCaseData = new List<CrmCaseOutputModel>
                    {
                        new CrmCaseOutputModel
                        {
                            Id = Guid.NewGuid()
                        }
                    }
                }
            };

            _caseManagementServiceMock.Setup(mock => mock.GetCasesByFilterAsync(It.IsAny<GetCaseByFiltersInputModel>()))
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetCRMCasesByFilters(request);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            var response = Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
            // Add appropriate assertions based on your test case
        }

        [Fact]
        public async Task GetCRMCaseById_ExistingId_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();

            var response = new OMSResponse
            {
                ResponseData = new CrmCaseOutputModel
                {
                    Id = Guid.NewGuid()
                }
            };

            _caseManagementServiceMock.Setup(mock => mock.GetCaseByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task CreateCaseDetails_ValidRequest_Returns201Created() 
        {
            // Arrange
            var request = new CreateCaseDetailsDto { /* Initialize with valid request data */ };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = ApiStatusConstants.Created,
                ResponseData = Guid.NewGuid().ToString()
            };

            _caseManagementServiceMock.Setup(service => service.CreateCaseDetailsAsync(It.IsAny<CreateCaseDetailsInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.CreateCaseDetails(request);

            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }

        [Fact]
        public async Task UpdateCaseDetails_ValidRequest_ReturnsOk()
        {
            // Arrange
            var request = new UpdateCaseDetailsDto { };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = 200
            };

            _caseManagementServiceMock.Setup(service => service.UpdateCaseDetailsAsync(It.IsAny<UpdateCaseDetailsInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.UpdateCaseDetails(request);

            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }

        [Fact]
        public async Task AssignCase_ValidRequest_Returns200OK() 
        { 
            // Arrange
            var request = new AssignCaseDto { };
        }
        public async Task AddCaseNote_ValidRequest_Returns201Created() 
        {
            // Arrange
            var request = new AddCaseNoteDto { };

            // Mock the behavior of CreateCaseDetailsAsync
            var expectedResult = new OMSResponse
            {
                ResponseCode = ApiStatusConstants.OK,
            };

            _caseManagementServiceMock.Setup(service => service.AssignCaseAsync(It.IsAny<AssignCaseInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.AssignCase(request);
                ResponseCode = ApiStatusConstants.Created,
                ResponseData = Guid.NewGuid().ToString()
            };

            _caseManagementServiceMock.Setup(service => service.AddCaseNoteAsync(It.IsAny<AddCaseNoteInputModel>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.AddCaseNote(request);

            // Assert
            Assert.IsType<ObjectResult>(result);
            var objectResult = (ObjectResult)result;
            Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);
            Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
            Assert.Same(expectedResult, objectResult.Value);
        }
      
        public async Task GetCaseOverviewById_WhenValidCaseId_ReturnsSuccessResultWithResponseData() 
        {
            // Arrange
            var id = Guid.NewGuid(); 

            var response = new OMSResponse
            {
                ResponseData = new CrmCaseOverviewOutputModel
                {
                }
            };

            _caseManagementServiceMock.Setup(mock => mock.GetCaseOverviewByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetCaseOverviewById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

    }
}

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class AddOnsControllerTests
    {
        private readonly AddOnsController _controller;
        private readonly Mock<ICrmAddOnsService> _addOnsMock;

        public AddOnsControllerTests()
        {
            _addOnsMock = new Mock<ICrmAddOnsService>();
            _controller = new AddOnsController(_addOnsMock.Object);
        }

        [Fact]
        public async Task GetAllServiceTypes_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmServiceTypesOutputModel>
                {
                    new CrmServiceTypesOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllServiceTypesAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCrmServiceTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllRequestTypes_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmRequestTypesOutputModel>
                {
                    new CrmRequestTypesOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllRequestTypesAsync(It.IsAny<int?>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCrmRequestTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseCategories_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseCode = 200,
                ResponseData = new List<CrmCaseCategoriesOutputModel>
                {
                    new CrmCaseCategoriesOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseCategoriesAsync(It.IsAny<int?>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseCategories();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseStatuses_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseStatusesOutputModel>
                {
                    new CrmCaseStatusesOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseStatusesAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseStatuses();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllServiceCaseTypes_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmServiceCaseTypesOutputModel>
                {
                    new CrmServiceCaseTypesOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllServiceCaseTypesAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllServiceCaseTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllServiceCaseItems_ReturnsSuccessResultWithResponseData() 
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmServiceCaseItemsOutputModel>
                {
                    new CrmServiceCaseItemsOutputModel
                    { 
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllServiceCaseItemsAsync(It.IsAny<int?>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllServiceCaseItems();
             
            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

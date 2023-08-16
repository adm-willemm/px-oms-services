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
        public async Task GetAllCaseArea_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseAreaOutputModel>
                {
                    new CrmCaseAreaOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseAreaAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseArea();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseSource_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseSourceOutputModel>
                {
                    new CrmCaseSourceOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseSourceAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseSource();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCasePriority_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseCode = 200,
                ResponseData = new List<CrmCasePriorityOutputModel>
                {
                    new CrmCasePriorityOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCasePriorityAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCasePriority();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseType_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseTypeOutputModel>
                {
                    new CrmCaseTypeOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseTypeAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseType();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseProblemType_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseProblemTypeOutputModel>
                {
                    new CrmCaseProblemTypeOutputModel
                    {
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseProblemTypeAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseProblemType();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseSolutionType_ReturnsSuccessResultWithResponseData() 
        {
            // Arrange
            var response = new OMSResponse
            {
                ResponseData = new List<CrmCaseSolutionTypeOutputModel>
                {
                    new CrmCaseSolutionTypeOutputModel
                    { 
                        Id = 1
                    }
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseSolutionTypeAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseSolutionType();
             
            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

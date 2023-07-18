using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses;
using OMS.WMS.CaseManagement.Api.Interface;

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
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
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

            _addOnsMock.Setup(mock => mock.GetAllRequestTypesAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCrmRequestTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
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

            _addOnsMock.Setup(mock => mock.GetAllCaseCategoriesAsync())
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllCaseCategories();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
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
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

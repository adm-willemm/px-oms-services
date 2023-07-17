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
            var data = new List<CrmServiceTypesOutputModel>
            {
                new CrmServiceTypesOutputModel
                {
                    Id = 1
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllServiceTypesAsync())
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetAllCrmServiceTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmServiceTypesOutputModel>>(successResult.Value);
        }

        [Fact]
        public async Task GetAllRequestTypes_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var data = new List<CrmRequestTypesOutputModel>
            {
                new CrmRequestTypesOutputModel
                {
                    Id = 1
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllRequestTypesAsync())
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetAllCrmRequestTypes();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmRequestTypesOutputModel>>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseCategories_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var data = new List<CrmCaseCategoriesOutputModel> 
            {
                new CrmCaseCategoriesOutputModel
                {
                    Id = 1
                } 
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseCategoriesAsync())
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetAllCaseCategories();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmRequestTypesOutputModel>>(successResult.Value);
        }

        [Fact]
        public async Task GetAllCaseStatuses_ReturnsSuccessResultWithResponseData() 
        {
            // Arrange
            var data = new List<CrmCaseStatusesOutputModel>
            {
                new CrmCaseStatusesOutputModel
                {
                    Id = 1 
                }
            };

            _addOnsMock.Setup(mock => mock.GetAllCaseStatusesAsync())
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetAllCaseStatuses();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmCaseStatusesOutputModel>>(successResult.Value);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Responses;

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
    }
}

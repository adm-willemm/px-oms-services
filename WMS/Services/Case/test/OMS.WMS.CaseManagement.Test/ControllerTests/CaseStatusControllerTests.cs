using BuildingBlocks.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CaseStatusControllerTests
    {
        private CaseStatusController _controller;
        private Mock<ICaseManagementRepository> _caseManagementRepositoryMock;

        public CaseStatusControllerTests()
        {
            _caseManagementRepositoryMock = new Mock<ICaseManagementRepository>();
            _controller = new CaseStatusController(_caseManagementRepositoryMock.Object);
        }

        [Fact]
        public async Task GetCRMCaseStatuses_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var data = new List<CRMCaseStatus>();
            _caseManagementRepositoryMock.Setup(mock => mock.GetCRMCaseStatuses(default))
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetCRMCaseStatuses();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmCaseStatusOutputModel>>(successResult.Value);
            Assert.Empty(response); // Add appropriate assertions based on your test case
        }

        [Fact]
        public async Task GetCRMCaseStatuses_ReturnsBadRequestResultOnException()
        {
            // Arrange
            _caseManagementRepositoryMock.Setup(mock => mock.GetCRMCaseStatuses(default))
                .ThrowsAsync(new Exception("Simulated exception"));

            // Act
            var result = await _controller.GetCRMCaseStatuses();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<BadRequestObjectResult>(result);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var error = Assert.IsType<Exception>(badRequestResult.Value);
            Assert.Equal("Simulated exception", error.Message);
        }
    }
}

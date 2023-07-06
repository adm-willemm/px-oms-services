using BuildingBlocks.Domain.Entities.CaseEntities;
using BuildingBlocks.Domain.Models.Response;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;
using System.Runtime.Intrinsics.Arm;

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
            var request = new CaseFilterRequest();
            var data = new List<CRMCase>();
            var pagedData = new BaseApiResponse<PagedList<CRMCase>>
            {
                Data = new PagedList<CRMCase>(data, data.Count, 1, 10),
                Success = true
            };

            _caseManagementServiceMock.Setup(mock => mock.GetCasesByFilterAsync(It.IsAny<CaseFilterRequest>()))
                .ReturnsAsync(pagedData);

            // Act
            var result = await _controller.GetCRMCasesByFilters(request);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            var response = Assert.IsAssignableFrom<BaseApiResponse<PagedList<CRMCase>>>(successResult.Value);
            // Add appropriate assertions based on your test case
        }

        [Fact]
        public async Task GetCRMCasesByFilters_ExceptionThrown_ReturnsBadRequestResult()
        {
            // Arrange
            var request = new CaseFilterRequest();
            _caseManagementServiceMock.Setup(mock => mock.GetCasesByFilterAsync(It.IsAny<CaseFilterRequest>()))
                .ThrowsAsync(new Exception("Simulated exception"));

            // Act
            var result = await _controller.GetCRMCasesByFilters(request);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var badRequestResult = Assert.IsType<ObjectResult>(result);
            var error = Assert.IsType<Exception>(badRequestResult.Value);
            Assert.Equal("Simulated exception", error.Message);
        }

        [Fact]
        public async Task GetCRMCaseById_ExistingId_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            var data = new CrmCaseOutputModel
            {
                Id = Guid.NewGuid()
            };
            _caseManagementServiceMock.Setup(mock => mock.GetCaseByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(BaseApiResponse<CrmCaseOutputModel>.CustomExistsResponse(data));

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<CrmCaseOutputModel>(successResult.Value);
            // Add appropriate assertions based on your test case
        }

        [Fact]
        public async Task GetCRMCaseById_NonExistingId_ReturnsSuccessResultWithNullResponseData()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            _caseManagementServiceMock.Setup(mock => mock.GetCaseByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((string id) => null);

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            Assert.Null(successResult.Value);
        }
    }
}

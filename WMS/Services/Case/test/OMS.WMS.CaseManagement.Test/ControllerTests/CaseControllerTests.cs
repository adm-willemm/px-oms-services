using BuildingBlocks.Domain.Constants;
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
        public async Task GetCRMCaseById_ExistingId_ReturnsSuccessResultWithResponseData()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            var data = new BaseApiResponse<CrmCaseOutputModel>
            {
                Data = new CrmCaseOutputModel
                {
                    Id = Guid.NewGuid()
                },
            };
            _caseManagementServiceMock.Setup(mock => mock.GetCaseByIdAsync(It.IsAny<string>()))
                .ReturnsAsync(BaseApiResponse<CrmCaseOutputModel>.CustomExistsResponse(true, data));

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            var response = Assert.IsAssignableFrom<BaseApiResponse<CrmCaseOutputModel>>(successResult.Value);
            // Add appropriate assertions based on your test case
        }

        [Fact] 
        public async Task GetCRMCaseById_NonExistingId_Returns404NotFoundResult()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            _caseManagementServiceMock.Setup(mock => mock.GetCaseByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((string id) => new BaseApiResponse<CrmCaseOutputModel>
                {
                    Data = null,
                    StatusCode = ApiStatusConstants.NotFound
                });

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(successResult.StatusCode, ApiStatusConstants.NotFound);
        }
    }
}

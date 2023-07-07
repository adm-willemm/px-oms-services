using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities.CaseEntities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;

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
            var data = new List<CrmCaseOutputModel>
            {
                new CrmCaseOutputModel
                {
                    Id = Guid.NewGuid(),
                }
            };

            // Create a mock HttpResponse
            var mockResponse = new Mock<HttpResponse>();

            // Set up the response headers
            mockResponse.Setup(r => r.Headers.Add("Pagination", It.IsAny<string>()));
            mockResponse.Setup(r => r.Headers.Add("Access-Control-Expose-Headers", "Pagination"));

            // Call the AddPaginationHeader method with the mock response
            int currentPage = 1;
            int itemsPerPage = 10;
            int totalItems = 100;
            int totalPages = 10;

            mockResponse.Object.AddPaginationHeader(currentPage, itemsPerPage, totalItems, totalPages);

            var pagedData = new PagedList<CrmCaseOutputModel>(data, data.Count, 1, 10);

            _caseManagementServiceMock.Setup(mock => mock.GetCasesByFilterAsync(It.IsAny<CaseFilterRequest>()))
                .ReturnsAsync(pagedData);

            // Act
            var result = await _controller.GetCRMCasesByFilters(request);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<PagedList<CRMCase>>(successResult.Value);
            // Add appropriate assertions based on your test case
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
                .ReturnsAsync(data);

            // Act
            var result = await _controller.GetCRMCaseById(id);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<CrmCaseOutputModel>(successResult.Value);
            // Add appropriate assertions based on your test case
        }
    }
}

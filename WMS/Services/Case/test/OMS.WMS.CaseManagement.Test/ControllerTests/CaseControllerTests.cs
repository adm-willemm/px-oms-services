using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.Extensions.Configuration;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{

    public class CaseControllerTests
    {
        private readonly Mock<IMediator> _mockMediator;
        private readonly Mock<IConfiguration> _mockConfig;
        private readonly CaseController _caseController;

        public CaseControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            _mockConfig = new Mock<IConfiguration>();
            _caseController = new CaseController(_mockMediator.Object, _mockConfig.Object);
        }

        [Fact]
        public async Task CreateCase_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new CreateCaseRequest();
            _mockMediator.Setup(m => m.Send(It.IsAny<CreateCaseCommand>(), default))
                         .ReturnsAsync(OMSResponse.CreateResponse(1.GetSpCreateResponse<CRMCaseNote>()));

            // Act
            var result = await _caseController.CreateCase(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.Created, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task UpdateCase_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new CRMCaseDto();
            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateCaseCommand>(), default))
                         .ReturnsAsync(OMSResponse.UpdateResponse(1.GetSpUpdateResponse<CRMCase>())); 

            // Act
            var result = await _caseController.UpdateCase(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task DeleteCase_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new DeleteCaseRequest();
            _mockMediator.Setup(m => m.Send(It.IsAny<DeleteCaseCommand>(), default)) 
                         .ReturnsAsync(OMSResponse.DeleteResponse(1.GetSpDeleteResponse<CRMCase>()));

            // Act
            var result = await _caseController.DeleteCase(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task GetCRMCaseById_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var caseId = Guid.NewGuid();
            _mockMediator.Setup(m => m.Send(It.IsAny<GetCaseByIdQuery>(), default))
                         .ReturnsAsync(OMSResponse.CustomExistsResponse(new CRMCase()));

            // Act
            var result = await _caseController.GetCrmCaseById(caseId);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }
    }
}

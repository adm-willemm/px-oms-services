using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CaseNoteControllerTests
    {
        private readonly Mock<IMediator> _mockMediator;
        private readonly CaseNoteController _caseNoteController;

        public CaseNoteControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            _caseNoteController = new CaseNoteController(_mockMediator.Object);
        }

        [Fact]
        public async Task AddCaseNote_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new AddCaseNoteRequest();
            _mockMediator.Setup(m => m.Send(It.IsAny<AddCaseNoteCommand>(), default))
                         .ReturnsAsync(OMSResponse.CreateResponse(1.GetSpCreateResponse<CRMCaseNote>()));

            // Act
            var result = await _caseNoteController.AddCaseNote(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.Created, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task UpdateCaseNote_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new UpdateCaseNoteRequest(); 
            _mockMediator.Setup(m => m.Send(It.IsAny<UpdateCaseNoteCommand>(), default))
                         .ReturnsAsync(OMSResponse.UpdateResponse(1.GetSpUpdateResponse<CRMCaseNote>()));

            // Act
            var result = await _caseNoteController.UpdateCaseNote(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task DeleteCaseNote_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var request = new DeleteCaseNoteRequest();
            _mockMediator.Setup(m => m.Send(It.IsAny<DeleteCaseNoteCommand>(), default))
                         .ReturnsAsync(OMSResponse.DeleteResponse(1.GetSpDeleteResponse<CRMCaseNote>()));

            // Act
            var result = await _caseNoteController.DeleteCaseNote(request);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task GetCaseNoteById_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var caseNoteId = Guid.NewGuid();
            _mockMediator.Setup(m => m.Send(It.IsAny<GetCaseNoteByIdQuery>(), default))
                         .ReturnsAsync(OMSResponse.CustomExistsResponse(new CRMCaseNote()));

            // Act
            var result = await _caseNoteController.GetCaseNoteById(caseNoteId);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task GetCaseNotesByCaseId_ShouldReturnCorrectStatusCode()
        {
            // Arrange
            var caseId = Guid.NewGuid();
            _mockMediator.Setup(m => m.Send(It.IsAny<GetCaseNotesByCaseIdQuery>(), default))
                         .ReturnsAsync((OMSResponse.CustomExistsResponse(new List<CRMCaseNote> { new CRMCaseNote() })));

            // Act
            var result = await _caseNoteController.GetCaseNotesByCaseId(caseId);

            // Assert
            Assert.NotNull(result);
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(ApiStatusConstants.OK, statusCodeResult.StatusCode);
        }
    }

}

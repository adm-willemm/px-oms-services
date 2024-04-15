using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CrmTeamControllerTests
    {
        private readonly CrmTeamController _controller;
        private readonly Mock<ICrmTeamService> _crmTeamMock;
        private readonly Mock<IMediator> _mediator;

        public CrmTeamControllerTests()
        {
            _crmTeamMock = new Mock<ICrmTeamService>();
            _mediator = new Mock<IMediator>();
            _controller = new CrmTeamController(_crmTeamMock.Object, _mediator.Object);
        }

        [Fact]
        public async Task GetAllCrmTeam_ReturnsCrmTeam()
        {
            // Arrange 

            var response = new OMSResponse
            {
                ResponseData = new List<CrmTeamOutputModel>
                {
                    new CrmTeamOutputModel
                    {
                        Id = Guid.NewGuid(),
                        Description = "Team 1"
                    },
                    new CrmTeamOutputModel
                    {
                        Id = Guid.NewGuid(),
                        Description = "Team 2"
                    }
                }
            };

            _crmTeamMock.Setup(mock => mock.GetAllCrmTeamAsync())
                .ReturnsAsync(response);

            // Act 
            var result = await _controller.GetAllCrmTeam();

            // Assert 
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

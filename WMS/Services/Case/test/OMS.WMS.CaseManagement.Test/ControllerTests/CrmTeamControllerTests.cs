namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CrmTeamControllerTests
    {
        private readonly CrmTeamController _controller;
        private readonly Mock<ICrmTeamService> _crmTeamMock;

        public CrmTeamControllerTests()
        {
            _crmTeamMock = new Mock<ICrmTeamService>();
            _controller = new CrmTeamController(_crmTeamMock.Object);
        }

        [Fact]
        public async Task GetAllCrmTeam_ReturnsAllTeam()  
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

        [Fact]
        public async Task GetAllCrmUsersByCompanyId_WhenValidCompanyIdId_ReturnsUsers()
        {
            // Arrange 
            Guid companyId = Guid.NewGuid();
            Guid personId = Guid.NewGuid();

            var response = new OMSResponse
            {
                ResponseData = new List<CrmUsersOutputModel>
                {
                    new CrmUsersOutputModel
                    {
                        PersonId = personId
                    }
                }
            };

            _crmTeamMock.Setup(mock => mock.GetAllCrmUsersByCompanyIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act 
            var result = await _controller.GetAllCrmUsersByCompanyId(companyId);

            // Assert 
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Controllers;
using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses;
using OMS.WMS.CaseManagement.Api.Interface;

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
        public async Task GetCrmTeamByRegionId_WhenValidRegionId_ReturnsSuccessResultWithResponseData() 
        {
            // Arrange
            Guid regionId = Guid.NewGuid();

            var data = new List<CrmTeamOutputModel>
            {
                new CrmTeamOutputModel
                {
                    Id = regionId,
                }
            };

            _crmTeamMock.Setup(mock => mock.GetCrmTeamByRegionIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(data);

            // Act 
            var result = await _controller.GetCrmTeamByRegionId(regionId);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmTeamOutputModel>>(successResult.Value);
        }


        [Fact]
        public async Task GetAllCrmTeamMembersByTeamId_WhenValidTeamId_ReturnsTeamMember()  
        {
            // Arrange 
            Guid teamId = Guid.NewGuid();
            Guid personId = Guid.NewGuid();
             
            var data = new List<CrmTeamMembersOutputModel>
            {
                new CrmTeamMembersOutputModel
                {
                    CrmTeamId = teamId,
                    UserId = personId
                }
            };

            _crmTeamMock.Setup(mock => mock.GetAllCrmTeamMembersByTeamIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(data);

            // Act 
            var result = await _controller.GetAllCrmTeamMembersByTeamId(teamId);

            // Assert 
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsAssignableFrom<List<CrmTeamMembersOutputModel>>(successResult.Value);
        }
    }
}

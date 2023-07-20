using BuildingBlocks.Domain.Models.Response;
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

            var response = new OMSResponse
            {
                ResponseCode = 200,
                ResponseData = new List<CrmTeamOutputModel>
                {
                    new CrmTeamOutputModel
                    {
                        Id = regionId,
                    }
                }
            };

            _crmTeamMock.Setup(mock => mock.GetCrmTeamByRegionIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act 
            var result = await _controller.GetCrmTeamByRegionId(regionId);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }


        [Fact]
        public async Task GetAllCrmTeamMembersByTeamId_WhenValidTeamId_ReturnsTeamMember()  
        {
            // Arrange 
            Guid teamId = Guid.NewGuid();
            Guid personId = Guid.NewGuid();

            var response = new OMSResponse
            {
                ResponseData = new List<CrmTeamMembersOutputModel>
                {
                    new CrmTeamMembersOutputModel
                    {
                        CrmTeamId = teamId,
                        UserId = personId
                    }
                }
            };

            _crmTeamMock.Setup(mock => mock.GetAllCrmTeamMembersByTeamIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(response);

            // Act 
            var result = await _controller.GetAllCrmTeamMembersByTeamId(teamId);

            // Assert 
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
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
            Assert.IsType<OkObjectResult>(result);
            var successResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

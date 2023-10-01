using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Test.ControllerTests
{
    public class CrmPersonControllerTests
    {
        private readonly CrmPersonController _controller;
        private readonly Mock<ICrmPersonService> _crmPersonMock;

        public CrmPersonControllerTests()
        {
            _crmPersonMock = new Mock<ICrmPersonService>();
            _controller = new CrmPersonController(_crmPersonMock.Object);
        }


        [Fact]
        public async Task GetAllCrmPersonsByFilter_ReturnsCrmPersons()
        {
            // Arrange 
            Guid companyId = Guid.NewGuid();
            var request = new GetCrmPersonsByFiltersInputModel { CompanyId = companyId };

            var response = new OMSResponse
            {
                ResponseData = new List<CrmPersonsOutputModel>
                {
                    new CrmPersonsOutputModel
                    {
                        PersonId = Guid.NewGuid(),
                    }
                }
            };

            _crmPersonMock.Setup(mock => mock.GetAllCrmPersonsByFilterAsync(It.IsAny<GetCrmPersonsByFiltersInputModel>()))
                .ReturnsAsync(response);

            // Act 
            var result = await _controller.GetAllCrmPersonsByFilter(request);

            // Assert 
            Assert.NotNull(result);
            Assert.IsType<ObjectResult>(result);
            var successResult = Assert.IsType<ObjectResult>(result);
            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
        }
    }
}

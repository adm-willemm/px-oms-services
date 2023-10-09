//using OMS.WMS.UserProfile.Service.Models.Input;
//using OMS.WMS.UserProfile.Service.Models.Output;

//namespace OMS.WMS.UserProfile.Test.ControllerTests
//{
//    public class CrmPersonControllerTests
//    {
//        private readonly PersonController _controller;
//        private readonly Mock<IPersonService> _crmPersonMock;

//        public CrmPersonControllerTests()
//        {
//            _crmPersonMock = new Mock<IPersonService>();
//            _controller = new CrmPersonController(_crmPersonMock.Object);
//        }


//        [Fact]
//        public async Task GetAllCrmPersonsByFilter_ReturnsCrmPersons()
//        {
//            // Arrange 
//            Guid companyId = Guid.NewGuid();
//            var request = new GetPersonsByFiltersInputModel { CompanyId = companyId };

//            var response = new OMSResponse
//            {
//                ResponseData = new List<PersonsOutputModel>
//                {
//                    new PersonsOutputModel
//                    {
//                        PersonId = Guid.NewGuid(),
//                    }
//                }
//            };

//            _crmPersonMock.Setup(mock => mock.GetAllCrmPersonsByFilterAsync(It.IsAny<GetPersonsByFiltersInputModel>()))
//                .ReturnsAsync(response);

//            // Act 
//            var result = await _controller.GetAllCrmPersonsByFilter(request);

//            // Assert 
//            Assert.NotNull(result);
//            Assert.IsType<ObjectResult>(result);
//            var successResult = Assert.IsType<ObjectResult>(result);
//            Assert.IsAssignableFrom<OMSResponse>(successResult.Value);
//        }
//    }
//}

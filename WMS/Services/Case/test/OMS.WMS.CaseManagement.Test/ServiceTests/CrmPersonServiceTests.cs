using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmPerson;
using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Test.ServiceTests;

public class CrmPersonServiceTests
{
    private Mock<IMediator> _mediatorMock;
    private CrmPersonService _crmPersonService;

    public CrmPersonServiceTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _crmPersonService = new CrmPersonService(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAllCrmPersonsByFilterAsync_Should_ReturnsCrmPersons()
    {
        // Arrange
        var request = new GetCrmPersonsByFiltersInputModel { CompanyId = Guid.NewGuid() };
        var expectedResponse = new OMSResponse();

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCrmPersonsByFilterQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _crmPersonService.GetAllCrmPersonsByFilterAsync(request);

        // Assert
        Assert.Equal(expectedResponse, result);
        _mediatorMock.Verify(
            m => m.Send(It.Is<GetAllCrmPersonsByFilterQuery>(c => c.Model == request), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
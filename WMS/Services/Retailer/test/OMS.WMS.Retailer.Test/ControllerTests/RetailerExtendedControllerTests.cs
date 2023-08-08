using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Retailer.Test.ControllerTests;

public partial class RetailerControllerTests
{
    [Fact]
    public async Task CreateTerminal_Successful()
    {
        // Arrange
        var activationDate = DateTime.Now;
        var inventoryId = Guid.NewGuid();
        var retailerId = Guid.NewGuid();
        var tellerId = Guid.NewGuid();

        var createTerminalRequest = new CreateTerminalRequest
        {
            TemplateName = "test",
            FinancialClass = "123TYS",
            ActivationDate = activationDate,
            CommisionClass = "test",
            InventoryId = inventoryId,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3
        };

        var expectedResult = new RetailerTerminalDto
        {
            Id = Guid.NewGuid(),
            TemplateName = "test",
            FinancialClass = "123TYS",
            ActivationDate = activationDate,
            CommisionClass = "test",
            InventoryId = inventoryId,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3,
            RetailerId = retailerId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTerminalCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateTerminal(createTerminalRequest, retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result.Value);
        Assert.Equal(200, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTerminalCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateTerminal_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var activationDate = DateTime.Now;
        var inventoryId = Guid.NewGuid();
        var retailerId = Guid.NewGuid();
        var tellerId = Guid.NewGuid();

        var createTerminalRequest = new CreateTerminalRequest
        {
            TemplateName = "test",
            FinancialClass = "123TYS",
            ActivationDate = activationDate,
            CommisionClass = "test",
            InventoryId = inventoryId,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3
        };

        var expectedResult = new RetailerTerminalDto
        {
            Id = Guid.NewGuid(),
            TemplateName = "test",
            FinancialClass = "123TYS",
            ActivationDate = activationDate,
            CommisionClass = "test",
            InventoryId = inventoryId,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3,
            RetailerId = retailerId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTerminalCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _retailerController.CreateTerminal(createTerminalRequest, retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTerminalCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateTerminal_ErrorDuringCreation()
    {
        // Arrange
        var activationDate = DateTime.Now;
        var inventoryId = Guid.NewGuid();
        var retailerId = Guid.NewGuid();
        var tellerId = Guid.NewGuid();

        var createTerminalRequest = new CreateTerminalRequest
        {
            TemplateName = "test",
            FinancialClass = "123TYS",
            ActivationDate = activationDate,
            CommisionClass = "test",
            InventoryId = inventoryId,
            RetailerTellerId = tellerId,
            TerminalNumber = "12DGSH",
            TerminalTypeId = 3
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateTerminalCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomResponse(false));

        // Act
        var result = await _retailerController.CreateTerminal(createTerminalRequest, retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(500, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateTerminalCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateRetailerStatus_Successful()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var updateRetailerStatusRequest = new UpdateRetailerStatusRequest
        {
             RetailerStatusId = 2
        };

        var expectedResult = new RetailerProfileDto
        {
            RetailerStatusId = 2,
            A3Frame = 3,
            CompanyId = Guid.NewGuid(),
            AgeComplianceSticker = 2,
            CommissionClass = "S234",
            RetailerId = "RET273828"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateRetailerProfileStatusCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _retailerController.UpdateRetailerStatus(updateRetailerStatusRequest, retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateRetailerProfileStatusCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateRetailerStatus_RetailerNotFound_ReturnsNotFound()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var updateRetailerStatusRequest = new UpdateRetailerStatusRequest
        {
            RetailerStatusId = 2
        };

        RetailerProfileDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateRetailerProfileStatusCommand>(), default))
             .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _retailerController.UpdateRetailerStatus(updateRetailerStatusRequest, retailerId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateRetailerProfileStatusCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateRetailerProfile_Successful()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var updateRetailerProfileRequest = new UpdateRetailerProfileRequest
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClass = "S234"
        };

        var expectedResult = new RetailerProfileDto
        {
            RetailerStatusId = 2,
            A3Frame = 3,
            CompanyId = Guid.NewGuid(),
            AgeComplianceSticker = 2,
            CommissionClass = "S234",
            RetailerId = "RET273828"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateRetailerProfileCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _retailerController.UpdateRetailerProfile(updateRetailerProfileRequest, retailerId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateRetailerProfileCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateRetailerProfile_RetailerNotFound_ReturnsNotFound()
    {
        // Arrange
        var retailerId = Guid.NewGuid();
        var updateRetailerProfileRequest = new UpdateRetailerProfileRequest
        {
            A3Frame = 3,
            AgeComplianceSticker = 2,
            CommissionClass = "S234"
        };

        RetailerProfileDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateRetailerProfileCommand>(), default))
             .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _retailerController.UpdateRetailerProfile(updateRetailerProfileRequest, retailerId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateRetailerProfileCommand>(), default), Times.Once);
    }
}
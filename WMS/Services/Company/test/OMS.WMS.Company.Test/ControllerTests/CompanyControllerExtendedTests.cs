using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Test.ControllerTests;

public partial class CompanyControllerTests
{
    [Fact]
    public async Task CreateCompanyBranch_Successful()
    {
        // Arrange
        var parentCompanyId = Guid.NewGuid();
        var request = new CreateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            ParentCompanyId = parentCompanyId,
        };

        var expectedResult = new CompanyDto
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid(),
            ParentCompanyId = parentCompanyId,
            BillToParentCompanyId = parentCompanyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyBranchCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyBranch(request) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyBranchCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompanyBranch_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var parentCompanyId = Guid.NewGuid();
        var request = new CreateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            ParentCompanyId = parentCompanyId,
        };

        var expectedResult = new CompanyDto
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid(),
            ParentCompanyId = parentCompanyId,
            BillToParentCompanyId = parentCompanyId
        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyBranchCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyBranch(request) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyBranchCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task DisableCompany_ValidInput_Success()
    {
        // Arrange                 
        var companyId = Guid.NewGuid();
        var disableCompanyRequest = new DisableCompanyRequest { IsActive = false, CompanyId = companyId };

        var expectedResponse = OMSResponse.SuccessResponse(true);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _companyController.DisableCompany(disableCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal(expectedResponse.Status, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<DisableCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task DisableCompany_InvalidInput_ReturnsNotFoundResult()
    {
        // Arrange        
        var companyId = Guid.NewGuid();
        var disableCompanyRequest = new DisableCompanyRequest { IsActive = false, CompanyId = companyId };
        CompanyDto company = null;

        var expectedResponse = OMSResponse.CustomExistsResponse(company);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _companyController.DisableCompany(disableCompanyRequest) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<DisableCompanyCommand>(), default), Times.Once);
    }             

    [Fact]
    public async Task UpdateCompany_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var updateCompanyRequest = new UpdateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            CompanyId = companyId,
        };

        var expectedResult = new CompanyDto
        {             
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid(),
            ParentCompanyId = companyId,
            BillToParentCompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompany(updateCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompany_CompanyNotFound_ReturnsNotFound()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var updateCompanyRequest = new UpdateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            CompanyId = companyId,
        };

        CompanyDto expectedResult = null;

       _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompany(updateCompanyRequest) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyBranch_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var parentCompanyId = Guid.NewGuid();
        var updateCompanyRequest = new UpdateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            BillToParentCompanyId = parentCompanyId,
             CompanyId = companyId
        };

        var expectedResult = new CompanyDto
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid(),
            ParentCompanyId = parentCompanyId,
            BillToParentCompanyId = parentCompanyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyBranch(updateCompanyRequest) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyBranch_CompanyNotFound_ReturnsNotFound()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var parentCompanyId = Guid.NewGuid();
        var updateCompanyRequest = new UpdateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            BillToParentCompanyId = parentCompanyId,
            CompanyId = companyId
        };

        CompanyDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default))
             .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyBranch(updateCompanyRequest) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default), Times.Once);
    }
}
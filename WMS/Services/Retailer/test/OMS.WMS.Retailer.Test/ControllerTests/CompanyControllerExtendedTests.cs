using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Retailer.Test.ControllerTests;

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
            BillToParentCompanyId = parentCompanyId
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
        var result = await _companyController.CreateCompanyBranch(request, parentCompanyId) as ObjectResult;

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
            BillToParentCompanyId = parentCompanyId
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
        var result = await _companyController.CreateCompanyBranch(request, parentCompanyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyBranchCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task DisableCompany_ValidInput_Success()
    {
        // Arrange
        var disableCompanyRequest = new DisableCompanyRequest { IsActive = false };
        var companyId = Guid.NewGuid();

        var expectedResponse = OMSResponse.SuccessResponse(true);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _companyController.DisableCompany(disableCompanyRequest, companyId) as ObjectResult;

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
        var disableCompanyRequest = new DisableCompanyRequest { IsActive = false };
        var companyId = Guid.NewGuid();
        CompanyDto company = null;

        var expectedResponse = OMSResponse.CustomExistsResponse(company);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<DisableCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _companyController.DisableCompany(disableCompanyRequest, companyId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<DisableCompanyCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompanyAddress_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int addressTypeId = 2;
        bool isPrimary = true;
        var addressId = Guid.NewGuid();
        var createCompanyAddressRequest = new CreateCompanyAddressRequest
        {
            AddressTypeId = addressTypeId,
            IsPrimary = isPrimary,
            AddressId = addressId
        };

        var expectedResult = new CompanyAddressDto
        {
            AddressId = addressId,
            AddressTypeId = addressTypeId,
            CompanyId = companyId,
            IsPrimary = isPrimary
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyAddressCommand>(), CancellationToken.None))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyAddress(createCompanyAddressRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompanyAddress_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int addressTypeId = 2;
        bool isPrimary = true;
        var addressId = Guid.NewGuid();
        var createCompanyAddressRequest = new CreateCompanyAddressRequest
        {
            AddressTypeId = addressTypeId,
            IsPrimary = isPrimary,
            AddressId = addressId
        };

        var expectedResult = new CompanyAddressDto
        {
            AddressId = addressId,
            AddressTypeId = addressTypeId,
            CompanyId = companyId,

        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyAddress(createCompanyAddressRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyAddress_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int addressTypeId = 2;
        bool isPrimary = true;
        var addressId = Guid.NewGuid();
        var createCompanyAddressRequest = new UpdateCompanyAddressRequest
        {
            AddressTypeId = addressTypeId,
            IsPrimary = isPrimary,
            AddressId = addressId
        };

        var expectedResult = new CompanyAddressDto
        {
            AddressId = addressId,
            AddressTypeId = addressTypeId,
            CompanyId = companyId,
            IsPrimary = isPrimary
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyAddress(createCompanyAddressRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyAddress_CompanyNotFound()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int addressTypeId = 2;
        bool isPrimary = true;
        var addressId = Guid.NewGuid();
        var createCompanyAddressRequest = new UpdateCompanyAddressRequest
        {
            AddressTypeId = addressTypeId,
            IsPrimary = isPrimary,
            AddressId = addressId
        };

        CompanyDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyAddressCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyAddress(createCompanyAddressRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyAddressCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompanyContactPerson_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int contactTypeId = 2;
        var personId = Guid.NewGuid();
        bool isPrimary = true;
        var createCompanyContactPersonRequest = new CreateCompanyContactPersonRequest
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId
        };

        var expectedResult = new CompanyContactPersonDto
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId,
            CompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyContactPersonCommand>(), CancellationToken.None))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyContactPerson(createCompanyContactPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyContactPersonCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateCompanyContactPerson_AlreadyExists_ReturnsConflict()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int contactTypeId = 2;
        var personId = Guid.NewGuid();
        bool isPrimary = true;
        var createCompanyContactPersonRequest = new CreateCompanyContactPersonRequest
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId
        };

        var expectedResult = new CompanyContactPersonDto
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId,
            CompanyId = companyId
        };


        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateCompanyContactPersonCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomObjectExistsResponse(expectedResult));

        // Act
        var result = await _companyController.CreateCompanyContactPerson(createCompanyContactPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(409, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<CreateCompanyContactPersonCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyContactPerson_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int contactTypeId = 2;
        var personId = Guid.NewGuid();
        bool isPrimary = true;
        var updateCompanyContactPersonRequest = new UpdateCompanyContactPersonRequest
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId
        };

        var expectedResult = new CompanyContactPersonDto
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId,
            CompanyId = companyId
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyContactPersonCommand>(), default))
            .ReturnsAsync(OMSResponse.SuccessResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyContactPerson(updateCompanyContactPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(200, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyContactPersonCommand>(), default), Times.Once);
    }

    [Fact]
    public async Task UpdateCompanyContactPerson_CompanyNotFound()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        int contactTypeId = 2;
        var personId = Guid.NewGuid();
        bool isPrimary = true;
        var updateCompanyContactPersonRequest = new UpdateCompanyContactPersonRequest
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId
        };

        CompanyDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyContactPersonCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyContactPerson(updateCompanyContactPersonRequest, companyId) as ObjectResult;

        // Assert
        Assert.NotNull(result);
        Assert.Equal(404, result.StatusCode);
        Assert.Same(expectedResult, result.Value);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyContactPersonCommand>(), default), Times.Once);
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
            VatRegNumber = "TINSED12342"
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
        var result = await _companyController.UpdateCompany(updateCompanyRequest, companyId) as ObjectResult;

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
            VatRegNumber = "TINSED12342"
        };

        CompanyDto expectedResult = null;

       _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyCommand>(), default))
            .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompany(updateCompanyRequest, companyId) as ObjectResult;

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
            BillToParentCompanyId = parentCompanyId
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
        var result = await _companyController.UpdateCompanyBranch(updateCompanyRequest, companyId) as ObjectResult;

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
            BillToParentCompanyId = parentCompanyId
        };

        CompanyDto expectedResult = null;

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default))
             .ReturnsAsync(OMSResponse.CustomExistsResponse(expectedResult));

        // Act
        var result = await _companyController.UpdateCompanyBranch(updateCompanyRequest, companyId) as ObjectResult;

        // Assert
        Assert.Null(result.Value);
        Assert.Equal(404, result.StatusCode);

        _mediatorMock.Verify(m => m.Send(It.IsAny<UpdateCompanyBranchCommand>(), default), Times.Once);
    }
}
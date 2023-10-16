using OMS.WMS.Data;
using OMS.WMS.Company.Api.Controllers;

namespace OMS.WMS.Company.Test.ServiceTests;
using BuildingBlocks.Domain.Entities;

public class CompanyServiceTests
{
    private readonly Mock<IRepositoryService<Company>> _repositoryMock;
    private readonly Mock<IRepositoryService<CompanyAddress>> _companyAddressRepositoryMock;
    private readonly Mock<IRepositoryService<CompanyContactPerson>> _companyContactRepositoryMock;
    private readonly Mock<IRepositoryService<CompanyType>> _companyTypeRepositoryMock;
    private readonly ICompanyService _companyService;
    private readonly Mock<OMSWMSDbContext> _contextMock;
    public CompanyServiceTests()
    {
        _repositoryMock = new Mock<IRepositoryService<Company>>();
        _companyAddressRepositoryMock = new Mock<IRepositoryService<CompanyAddress>>();
        _companyContactRepositoryMock = new Mock<IRepositoryService<CompanyContactPerson>>();
        _companyTypeRepositoryMock = new Mock<IRepositoryService<CompanyType>>();
        _contextMock = new Mock<OMSWMSDbContext>();
        _companyService = new CompanyService(_repositoryMock.Object, _companyAddressRepositoryMock.Object, _companyContactRepositoryMock.Object, _contextMock.Object,
                            _companyTypeRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateCompany_Success()
    {
        // Arrange
        var request = new CreateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342"
        };

        var expectedCompanyProfile = new Company
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid()
        };
        
        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<Company>(), default))
            .ReturnsAsync(expectedCompanyProfile);

        // Act
        var result = await _companyService.CreateCompany(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedCompanyProfile, result);
    }

    [Fact]
    public async Task CreateCompany_ErrorResponse()
    {
        // Arrange
        var request = new CreateCompanyRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342"
        };
        
        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<Company>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _companyService.CreateCompany(request));
    }

    [Fact]
    public async Task CreateCompanyAddress_Success()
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

        var expectedResult = new CompanyAddress
        {
            AddressId = addressId,
            AddressTypeId = addressTypeId,
            CompanyId = companyId,
            IsPrimary = isPrimary
        };

        _companyAddressRepositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<CompanyAddress>(), default))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _companyService.CreateCompanyAddress(createCompanyAddressRequest, companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task CreateCompanyAddress_ErrorResponse()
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

        _companyAddressRepositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<CompanyAddress>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _companyService.CreateCompanyAddress(createCompanyAddressRequest, companyId));
    }

    [Fact]
    public async Task CreateCompanyBranch_Success()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var request = new CreateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
             ParentCompanyId = companyId,
        };

        var expectedCompanyProfile = new Company
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            Id = Guid.NewGuid()
        };

        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<Company>(), default))
            .ReturnsAsync(expectedCompanyProfile);

        // Act
        var result = await _companyService.CreateCompanyBranch(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedCompanyProfile, result);
    }

    [Fact]
    public async Task CreateCompanyBranch_ErrorResponse()
    {
        // Arrange
        var request = new CreateCompanyBranchRequest
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342"
        };

        _repositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<Company>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _companyService.CreateCompany(request));
    }

    [Fact]
    public async Task CreateCompanyContactPerson_Success()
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

        var expectedResult = new CompanyContactPerson
        {
            ContactTypeId = contactTypeId,
            IsPrimary = isPrimary,
            PersonId = personId,
            CompanyId = companyId
        };

        _companyContactRepositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<CompanyContactPerson>(), default))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _companyService.CreateCompanyContactPerson(createCompanyContactPersonRequest, companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task CreateCompanyContactPerson_ErrorResponse()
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

        _companyContactRepositoryMock
            .Setup(repo => repo.InsertAsync(It.IsAny<CompanyContactPerson>(), default))
            .ThrowsAsync(new Exception("Some error occurred."));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _companyService.CreateCompanyContactPerson(createCompanyContactPersonRequest, companyId));
    }

    [Fact]
    public async Task UpdateCompany_Successful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var updateCompanyRequest = new Company
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            ParentCompanyId = companyId,
            BillToParentCompanyId = companyId
        };

        _repositoryMock
           .Setup(repo => repo.UpdateAsync(It.IsAny<Company>(), default))
           .ReturnsAsync(true);

        // Act
        var result = await _companyService.UpdateCompany(updateCompanyRequest);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UpdateCompany_NotSuccessful()
    {
        // Arrange
        var companyId = Guid.NewGuid();
        var updateCompanyRequest = new Company
        {
            TradingAs = "SovTech-Africa",
            CKRegNo = "TSY12SOV",
            IsVatRegistered = true,
            VatRegNumber = "TINSED12342",
            ParentCompanyId = companyId,
            BillToParentCompanyId = companyId
        };

        _repositoryMock
            .Setup(repo => repo.UpdateAsync(It.IsAny<Company>(), default))
            .ReturnsAsync(false);

        // Act
        var result = await _companyService.UpdateCompany(updateCompanyRequest);

        // Assert
        Assert.False(result);
    }
}
namespace OMS.WMS.Retailer.Test.MappingTests;

public class DataConfigurationTests
{
    [Fact]
    public void ToRetailerDto_ShouldCreateRetailerDto_WithCorrectProperties()
    {
        // Arrange
        var request = new CreateRetailerProfileRequest
        {
            RetailerTypeId = 1,
            FinancialClassId = 2,
        };
        Guid companyId = Guid.NewGuid();

        // Act
        var result = request.ToRetailerDto(companyId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(companyId, result.CompanyId);
        Assert.Equal(request.RetailerTypeId, result.RetailerTypeId);
        Assert.Equal(request.FinancialClassId, result.FinancialClassId);
    }
}
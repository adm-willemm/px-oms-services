using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace BuildingBlocks.Test.InfrastructureTests.AttributesManager;

public class CSPHeaderTests
{
    [Fact]
    public async Task InvokeAsync_AddsCspHeader()
    {
        // Arrange
        var contextMock = new Mock<HttpContext>();
        var responseMock = new Mock<HttpResponse>();
        var headersMock = new Mock<IHeaderDictionary>();
        var featureCollectionMock = new Mock<IFeatureCollection>();
        var responseFeatureMock = new Mock<IHttpResponseFeature>();

        // Set up the response header mock
        responseMock.SetupGet(r => r.Headers).Returns(headersMock.Object);

        // Set up the response feature mock
        responseFeatureMock.SetupGet(f => f.Headers).Returns(headersMock.Object);

        // Set up the feature collection mock
        featureCollectionMock.Setup(f => f.Get<IHttpResponseFeature>()).Returns(responseFeatureMock.Object);

        // Set up the context mock
        contextMock.SetupGet(c => c.Response).Returns(responseMock.Object);
        contextMock.SetupGet(c => c.Features).Returns(featureCollectionMock.Object);

        var nextMock = new Mock<RequestDelegate>();
        var cspHeader = new CSPHeader(nextMock.Object);

        // Act
        await cspHeader.InvokeAsync(contextMock.Object);

        // Assert
        headersMock.Verify(h => h.Add("Content-Security-Policy", "default-src 'self'; script-src 'self' https://your-domain.com; style-src 'self' https://your-domain.com; img-src 'self' https://your-domain.com; font-src 'self' https://your-domain.com"), Times.Once);
        nextMock.Verify(next => next.Invoke(contextMock.Object), Times.Once);
    }
}

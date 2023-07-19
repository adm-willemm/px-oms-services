using BuildingBlocks.Infrastructure.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;

namespace BuildingBlocks.Test.InfrastructureTests.AttributesManager;

public class SecurityHeadersAttributeTests
{
    [Fact]
    public void OnResultExecuting_AddsSecurityHeaders_WhenResultIsViewResult()
    {
        // Arrange
        var actionContext = new ActionContext
        {
            HttpContext = new DefaultHttpContext(),
            RouteData = new RouteData(),
            ActionDescriptor = new ActionDescriptor()
        };
        var result = new ViewResult
        {
            ViewName = "TestView"
        };

        ResultExecutingContext context = new ResultExecutingContext(actionContext, new[] { Mock.Of<IFilterMetadata>() }, result, null!);

        var headersMock = new Mock<IHeaderDictionary>();
        var responseMock = new Mock<HttpResponse>();

        headersMock.Setup(h => h.ContainsKey(It.IsAny<string>())).Returns(false);
        headersMock.Setup(h => h.Add(It.IsAny<string>(), It.IsAny<StringValues>()));

        responseMock.SetupGet(r => r.Headers).Returns(headersMock.Object);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.SetupGet(c => c.Response).Returns(responseMock.Object);

        context.HttpContext = httpContextMock.Object;

        var attribute = new SecurityHeadersAttribute();

        // Act
        attribute.OnResultExecuting(context);

        // Assert
        headersMock.Verify(h => h.ContainsKey("X-Content-Type-Options"), Times.Once);
        headersMock.Verify(h => h.ContainsKey("X-Frame-Options"), Times.Once);
        headersMock.Verify(h => h.ContainsKey("Content-Security-Policy"), Times.Once);
        headersMock.Verify(h => h.ContainsKey("X-Content-Security-Policy"), Times.Once);
        headersMock.Verify(h => h.ContainsKey("Referrer-Policy"), Times.Once);

        headersMock.Verify(h => h.Add("X-Content-Type-Options", It.IsAny<StringValues>()), Times.Once);
        headersMock.Verify(h => h.Add("X-Frame-Options", It.IsAny<StringValues>()), Times.Once);

        var expectedCspValue = "default-src 'self'; object-src 'none'; frame-ancestors 'none'; sandbox allow-forms allow-same-origin allow-scripts; base-uri 'self';";
        headersMock.Verify(h => h.Add("Content-Security-Policy", It.Is<StringValues>(v => v.ToString() == expectedCspValue)), Times.Once);
        headersMock.Verify(h => h.Add("X-Content-Security-Policy", It.Is<StringValues>(v => v.ToString() == expectedCspValue)), Times.Once);

        headersMock.Verify(h => h.Add("Referrer-Policy", It.IsAny<StringValues>()), Times.Once);
    }

}
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.HttpClientManager;
using Moq.Protected;
using System.Net;

namespace BuildingBlocks.Test.InfrastructureTests;
public class HttpClientServiceTest
{
    private string _baseUrl;
    private string _endPoint;
    private object _jsonContent;
    private Dictionary<string, string> _headers;

    private HttpResponseMessage _httpResponse;

    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
    private readonly HttpClient _httpClientMock;

    private readonly HttpClientService _httpClientService;
    private Mock<HttpMessageHandler> _mockHttpMessageHandler;

    public HttpClientServiceTest()
    {
        _httpClientFactoryMock = new Mock<IHttpClientFactory>();

        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        _httpClientMock = new HttpClient(_mockHttpMessageHandler.Object);

        _httpClientService = new HttpClientService(_httpClientFactoryMock.Object);

        _httpClientFactoryMock.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(_httpClientMock);

        OneTimeSetup();
    }

    void OneTimeSetup()
    {
        // Arrange

        _baseUrl = "https://example.com";
        _endPoint = "/api/endpoint";
        _jsonContent = new { Name = "John", Age = 30 };
        _headers = new();

        _httpResponse = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(_jsonContent.SerializeValueJson()),
        };

    }

    [Fact]
    public async Task CreateRequestAsync_Returns_SuccessfulResponse()
    {
        // Arrange

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(_httpResponse);

        // Act
        var result = await _httpClientService.CreateRequestAsync(_baseUrl, _endPoint, _jsonContent, _headers);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(ApiStatusConstants.OK, result.StatusCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.Data);

        _httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task UpdateRequestAsync_Returns_SuccessfulResponse()
    {
        // Arrange
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(_httpResponse);

        // Act
        var result = await _httpClientService.UpdateRequestAsync(_baseUrl, _endPoint, _jsonContent, _headers);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(ApiStatusConstants.OK, result.StatusCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.Data);

        _httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task DeleteRequestAsync_Returns_SuccessfulResponse()
    {
        // Arrange
        _httpResponse = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(_httpResponse);

        // Act
        var result = await _httpClientService.DeleteRequestAsync(_baseUrl, _endPoint, _headers);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(ApiStatusConstants.OK, result.StatusCode);

        _httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Once);
    }


    [Fact]
    public async Task GetRequestAsync_Returns_SuccessfulResponse()
    {
        // Arrange

        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(_httpResponse);

        // Act
        var result = await _httpClientService.GetRequestAsync(_baseUrl, _endPoint, _headers);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(ApiStatusConstants.OK, result.StatusCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.Data);

        _httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Once);
    }
}

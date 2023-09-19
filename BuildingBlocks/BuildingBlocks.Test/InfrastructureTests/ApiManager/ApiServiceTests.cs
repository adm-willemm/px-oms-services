using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.HttpClientManager;
using Moq.Protected;
using System.Net;

namespace BuildingBlocks.Test.InfrastructureTests.ApiManager;
public class ApiServiceTests
{
    private string _baseUrl;
    private string _endPoint;
    private object? _jsonContent;
    private Dictionary<string, string>? _headers;

    private HttpResponseMessage _httpResponse;

    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
    private readonly HttpClient _httpClientMock;

    private readonly Infrastructure.HttpClientManager.ApiManager _httpClientService;
    private Mock<HttpMessageHandler> _mockHttpMessageHandler;

    public ApiServiceTests()
    {
        _httpClientFactoryMock = new Mock<IHttpClientFactory>();

        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        _httpClientMock = new HttpClient(_mockHttpMessageHandler.Object);

        _httpClientService = new Infrastructure.HttpClientManager.ApiManager(_httpClientFactoryMock.Object);

        _httpClientFactoryMock.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(_httpClientMock);
        _endPoint = "/api/endpoint";


        _baseUrl = "https://example.com";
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
        Assert.True(result.Status);
        Assert.Equal(ApiStatusConstants.OK, result.ResponseCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.ResponseData);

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
        Assert.True(result.Status);
        Assert.Equal(ApiStatusConstants.OK, result.ResponseCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.ResponseData);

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
        Assert.True(result.Status);
        Assert.Equal(ApiStatusConstants.OK, result.ResponseCode);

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
        Assert.True(result.Status);
        Assert.Equal(ApiStatusConstants.OK, result.ResponseCode);
        Assert.Equal(_jsonContent.SerializeJson(), result.ResponseData);

        _httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Once);
    }
}

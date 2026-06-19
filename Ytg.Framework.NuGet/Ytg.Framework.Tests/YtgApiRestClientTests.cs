using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;
using Ytg.Framework.Http;
using Ytg.UnitTest.Http;

namespace Ytg.Framework.Tests;

[TestFixture]
public class YtgApiRestClientTests : ApiTestBase<YtgApiRestClient>
{
    #region Unit Tests for Get calls
    [Test]
    public async Task YtgApiRestClient_OnGetAsync_Valid_Response()
    {
        var mockRoute = "/v1/customers/1";

        var mockAuthorizationToken = CreateMockAuthorizationToken("Admin");

        var sampleCustomer = Create<CustomerTestModel>();

        var mockParameters = CreateMockQueryParameters();

        var restClient = CreateRestClient(MockBaseUrl, mockAuthorizationToken, sampleCustomer);

        var result = await restClient.GetAsync(mockRoute, mockParameters);

        var sampleCustomerReturnedJson = await result.Content.ReadAsStringAsync();

        var sampleCustomerJson = JsonSerializer.Serialize<CustomerTestModel>(sampleCustomer, new JsonSerializerOptions(YtgJsonSerializerOptions.Default));

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(sampleCustomerReturnedJson, Is.EqualTo(sampleCustomerJson));
    }

    [Test]
    public void YtgApiRestClient_OnGetAsync_RouteInvalid_ExceptionResponse()
    {
        var mockRoute = string.Empty;

        var mockAuthorizationToken = CreateMockAuthorizationToken("Admin");

        var sampleCustomer = Create<CustomerTestModel>();

        var mockParameters = CreateMockQueryParameters();

        var restClient = CreateRestClient(MockBaseUrl, mockAuthorizationToken, sampleCustomer);

        Assert.ThrowsAsync<ArgumentException>(() => restClient.GetAsync(mockRoute, mockParameters));
    }

    [Test]
    public void YtgApiRestClient_OnGetAsync_BaseUrlInValid_ExceptionResponse()
    {
        var mockAuthorizationToken = CreateMockAuthorizationToken("Admin");

        var sampleCustomer = Create<CustomerTestModel>();

        var mockParameters = CreateMockQueryParameters();

        Assert.Throws<UriFormatException>(() => CreateRestClient(String.Empty, mockAuthorizationToken, sampleCustomer));
    }
    #endregion

    #region Unit Tests for Post Calls
    [Test]
    public async Task YtgApiRestClient_OnPostAsync_Valid_Response()
    {
        var mockRoute = "v1/users/preferences/grid-config";

        var mockAuthorizationToken = CreateMockAuthorizationToken("Admin");

        var sampleCustomer = Create<CustomerTestModel>();

        var restClient = CreateRestClient(MockBaseUrl, mockAuthorizationToken, sampleCustomer);

        var result = await restClient.PostAsync(mockRoute, sampleCustomer);

        var sampleCustomerReturnedJson = await result.Content.ReadAsStringAsync();

        var sampleCustomerJson = JsonSerializer.Serialize<CustomerTestModel>(sampleCustomer, new JsonSerializerOptions(YtgJsonSerializerOptions.Default));

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(sampleCustomerReturnedJson, Is.EqualTo(sampleCustomerJson));
    }
    #endregion

    private YtgApiRestClient CreateRestClient<T>(string baseUrl,
        string authorizationToken,
        T responseContent)
    {
        var mockHttpClientFactory = new Mock<IHttpClientFactory>();
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize<T>(responseContent, new JsonSerializerOptions(YtgJsonSerializerOptions.Default))),
            });
        var client = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri(baseUrl)
        };

        mockHttpClientFactory.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(client);

        var restClient = new YtgApiRestClient(mockHttpClientFactory.Object, MockBaseUrl, new JsonSerializerOptions(YtgJsonSerializerOptions.Default), authorizationToken, "application/json");

        return restClient;
    }
}

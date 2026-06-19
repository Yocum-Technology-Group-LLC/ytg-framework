using Microsoft.Net.Http.Headers;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Ytg.Framework.Http;

/// <summary>
/// The common api rest client
/// 
/// See the following for more information on the approach used here:
/// https://docs.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-6.0 
/// </summary>
public class YtgApiRestClient : IYtgApiRestClient
{
    public YtgApiRestClient(IHttpClientFactory httpClientFactory,
                         string baseUrl,
                         JsonSerializerOptions jsonSerializerOptions,
                         string contentType = "application/json")
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _jsonSerializerOptions = jsonSerializerOptions ?? new JsonSerializerOptions(Ytg.Framework.Http.YtgJsonSerializerOptions.Default);
        _baseUrl = baseUrl;
        _contentType = "application/json";
        AuthorizationToken = string.Empty;
    }

    public YtgApiRestClient(IHttpClientFactory httpClientFactory,
                         string baseUrl,
                         JsonSerializerOptions jsonSerializerOptions,
                         string authorizationToken,
                         string contentType = "application/json")
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _jsonSerializerOptions = jsonSerializerOptions ?? throw new ArgumentNullException(nameof(jsonSerializerOptions));
        _baseUrl = baseUrl;
        _authorizationToken = authorizationToken;
        _contentType = "application/json";
    }
    protected readonly string _baseUrl;
    protected readonly string _contentType;

    protected string _authorizationToken = string.Empty;
    public string AuthorizationToken
    {
        get
        {
            return _authorizationToken;
        }
        set
        {
            _authorizationToken = value;
        }
    }
    
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly JsonSerializerOptions _jsonSerializerOptions;

    protected string BaseUrl
    {
        get
        {
            return _baseUrl;
        }
    }
    string FullUrl(string resource)
    {
        if (string.IsNullOrWhiteSpace(BaseUrl))
        {
            return string.Empty;
        }

        if (!string.IsNullOrEmpty(resource))
        {
            var uri = new Uri(new Uri(BaseUrl), resource);
            return uri.ToString();
        }
        else
        {
            return BaseUrl;
        }
    }

    public virtual async Task<HttpResponseMessage> GetAsync(string resource,
                                     QueryParameters? queryParameters = null)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        if (queryParameters is not null &&
           queryParameters.Any())
        {
            url = $"{url}{queryParameters.ToQueryString()}";
        }

        var httpRequestMessage = new HttpRequestMessage(
            HttpMethod.Get,
            url)
        {
            Headers =
            {
                { HeaderNames.Accept, _contentType }
            }
        };

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpRequestMessage.Headers.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpClient = _httpClientFactory.CreateClient();

        var httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

        if (httpResponseMessage.IsSuccessStatusCode)
        {
            //TODO - Log it?
        }
        else
        {
            //TODO - Log it?
        }
        return httpResponseMessage;
    }

    public virtual async Task<HttpResponseMessage> PostAsync<TPostData>(string resource,
                                                            TPostData postData)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        StringContent? stringContent = null;
        if(postData is not null)
        {
            var postDataJson = JsonSerializer.Serialize(postData, _jsonSerializerOptions);

            stringContent = new StringContent(
                postDataJson,
                Encoding.UTF8,
                Application.Json);
        }
        
        var httpClient = _httpClientFactory.CreateClient();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpClient.DefaultRequestHeaders.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpResponseMessage = await httpClient.PostAsync(url, stringContent);

        return httpResponseMessage;
    }

    public virtual async Task<HttpResponseMessage> PostAsync(string resource)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        var httpClient = _httpClientFactory.CreateClient();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpClient.DefaultRequestHeaders.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpResponseMessage = await httpClient.PostAsync(url, null);

        return httpResponseMessage;
    }

    public virtual async Task<HttpResponseMessage> PutAsync<TPostData>(string resource,
                                                            TPostData postData)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        var postDataJson = new StringContent(
            JsonSerializer.Serialize(postData, _jsonSerializerOptions),
            Encoding.UTF8,
            System.Net.Mime.MediaTypeNames.Application.Json);

        var httpClient = _httpClientFactory.CreateClient();

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpClient.DefaultRequestHeaders.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpResponseMessage = await httpClient.PutAsync(url, postDataJson);

        return httpResponseMessage;
    }

    public virtual async Task<HttpResponseMessage> PutAsync(string resource)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        var httpClient = _httpClientFactory.CreateClient();

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpClient.DefaultRequestHeaders.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpResponseMessage = await httpClient.PutAsync(url, null);

        return httpResponseMessage;
    }

    public virtual async Task<HttpResponseMessage> DeleteAsync(string resource,
                                  QueryParameters? queryParameters = null)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var url = FullUrl(resource);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentNullException("The BaseUrl is missing. Check the configuration of your application.");
        }

        if (queryParameters is not null &&
            queryParameters.Any())
        {
            url = $"{url}{queryParameters.ToQueryString()}";
        }

        var httpRequestMessage = new HttpRequestMessage(
            HttpMethod.Delete,
            url)
        {
            Headers =
            {
                { HeaderNames.Accept, _contentType }
            }
        };

        var httpClient = _httpClientFactory.CreateClient();

        if (!string.IsNullOrWhiteSpace(AuthorizationToken))
        {
            httpClient.DefaultRequestHeaders.Add(HeaderNames.Authorization, AuthorizationToken);
        }

        var httpResponseMessage = await httpClient.DeleteAsync(url);

        return httpResponseMessage;
    }
}

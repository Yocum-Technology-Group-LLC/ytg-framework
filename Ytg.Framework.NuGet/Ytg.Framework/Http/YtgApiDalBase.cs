using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ytg.Framework.Http;

public class YtgApiDalBase
{
    protected readonly IYtgApiRestClient _restClient;
    protected readonly JsonSerializerOptions _jsonSerializerOptions;

    public YtgApiDalBase(IYtgApiRestClient restClient,
        JsonSerializerOptions jsonSerializerOptions)
    {
        _jsonSerializerOptions = jsonSerializerOptions;
        _restClient = restClient;
    }

    public virtual async Task<T?> GetAsync<T>(string resource,
                                     QueryParameters? queryParameters = null)
    {
        var httpResponseMessage = await _restClient.GetAsync(resource, queryParameters);

        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            using var contentStream =
                    await httpResponseMessage.Content.ReadAsStreamAsync();

            return await JsonSerializer.DeserializeAsync<T>(contentStream, _jsonSerializerOptions);
        }
        else
        {
            return default;
        }
    }

    public virtual async Task<TReturn?> PostAsync<TReturn, TPostData>(string resource,
                                                          TPostData postData)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var httpResponseMessage = await _restClient.PostAsync(resource, postData);

        if(httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            var content = httpResponseMessage.Content;

            if (content is not null)
            {
                var responseData = await content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<TReturn>(responseData, _jsonSerializerOptions);
            }
            else
            {
                return default;
            }
        }
        else
        {
            throw new HttpRequestException(httpResponseMessage.RequestMessage?.ToString() ?? "Unknown request");
        }
    }

    public virtual async Task<TReturn?> PostAsync<TReturn, TPostData>(string resource)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var httpResponseMessage = await _restClient.PostAsync(resource);

        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            var content = httpResponseMessage.Content;

            if (content is not null)
            {
                var responseData = await content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<TReturn>(responseData, _jsonSerializerOptions);
            }
            else
            {
                return default;
            }
        }
        else
        {
            throw new HttpRequestException(httpResponseMessage.RequestMessage?.ToString() ?? "Unknown request");
        }
    }

    public virtual async Task<TReturn?> PutAsync<TReturn, TPostData>(string resource,
                                                            TPostData postData)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var httpResponseMessage = await _restClient.PutAsync(resource, postData);

        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            var content = httpResponseMessage.Content;

            if (content is not null)
            {
                var responseData = await content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<TReturn>(responseData, _jsonSerializerOptions);
            }
            else
            {
                return default;
            }
        }
        else
        {
            throw new HttpRequestException(httpResponseMessage.RequestMessage?.ToString() ?? "Unknown request");
        }
    }

    public virtual async Task<TReturn?> PutAsync<TReturn, TPostData>(string resource)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var httpResponseMessage = await _restClient.PutAsync(resource);

        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            var content = httpResponseMessage.Content;

            if (content is not null)
            {
                var responseData = await content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<TReturn>(responseData, _jsonSerializerOptions);
            }
            else
            {
                return default;
            }
        }
        else
        {
            throw new HttpRequestException(httpResponseMessage.RequestMessage?.ToString() ?? "Unknown request");
        }
    }

    public virtual async Task DeleteAsync(string resource,
                                  QueryParameters queryParameters)
    {
        if (string.IsNullOrEmpty(resource))
        {
            throw new ArgumentException($"'{nameof(resource)}' cannot be null or empty.", nameof(resource));
        }

        var httpResponseMessage = await _restClient.DeleteAsync(resource, queryParameters);

        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
        {
            //TODO ???
        }
        else
        {
            throw new HttpRequestException(httpResponseMessage.RequestMessage?.ToString() ?? "Unknown request");
        }
    }
}

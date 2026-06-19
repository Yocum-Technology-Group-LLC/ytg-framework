using System.Net.Http;
using System.Threading.Tasks;

namespace Ytg.Framework.Http;

public interface IYtgApiRestClient
{
    Task<HttpResponseMessage> GetAsync(string resource, QueryParameters? queryParameters = null);
    Task<HttpResponseMessage> PostAsync<TPostData>(string resource, TPostData postData);
    Task<HttpResponseMessage> PostAsync(string resource);
    Task<HttpResponseMessage> PutAsync<TPostData>(string resource, TPostData postData);
    Task<HttpResponseMessage> PutAsync(string resource);
    Task<HttpResponseMessage> DeleteAsync(string resource, QueryParameters? queryParameters = null);

    string AuthorizationToken { get;  set; }
}

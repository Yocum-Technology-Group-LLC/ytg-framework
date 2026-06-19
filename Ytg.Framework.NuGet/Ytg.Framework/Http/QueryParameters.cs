using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ytg.Framework.Http;

public class QueryParameters : Dictionary<string, string>
{
    public string ToQueryString()
    {
        if (this.Any())
        {
            return $"?{HttpUtility.UrlEncode(string.Join("&", this.Select(kvp => $"{kvp.Key}={kvp.Value}")))}";
        }
        else
        {
            return string.Empty;
        }
    }
}

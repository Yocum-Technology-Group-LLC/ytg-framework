using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;

namespace Ytg.Framework.Identity;

public class ClaimsIdentityProvider : IIdentityProvider
{
    readonly ILogger<ClaimsIdentityProvider> _logger;

    public ClaimsIdentityProvider(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<ClaimsIdentityProvider>();
    }

    #region IIdentityProvider Implementation

    public T? GetUserId<T>()
    {
        try
        {
            var val = ClaimsPrincipal.Current?.FindFirst(YtgClaimType.UserId)?.Value;

            return val is not null ? (T)Convert.ChangeType(val, typeof(T)) : default;
        }
        catch (Exception)
        {
            _logger.LogInformation("The user does not have a UserId claim.");
            return default;
        }
    }

    public string? GetUserName()
    {
        var val = ClaimsPrincipal.Current?.FindFirst(ClaimTypes.Name)?.Value;

        if (!string.IsNullOrEmpty(val))
            return val;

        _logger.LogInformation("The user does not have a UserName claim.");
        return null;
    }

    #endregion
}

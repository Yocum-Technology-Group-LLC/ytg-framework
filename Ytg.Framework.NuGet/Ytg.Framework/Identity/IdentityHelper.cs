using Csla;
using System;
using System.Security.Claims;

namespace Ytg.Framework.Identity;

public class IdentityHelper : IIdentityHelper
{
    public string? GetUserName(ApplicationContext applicationContext)
    {
        if (applicationContext is not null &&
            applicationContext.User is not null &&
            applicationContext.User.Identity is not null)
        {
            var claimsIdentity = applicationContext.User.Identity as ClaimsIdentity;
            var userName = claimsIdentity?.FindFirst(YtgClaimType.UserName)?.Value;

            if (!string.IsNullOrEmpty(userName))
            {
                return userName;
            }
        }
        return null;
    }

    public T? GetUserId<T>(ApplicationContext applicationContext)
    {
        if (applicationContext is not null &&
            applicationContext.User is not null &&
            applicationContext.User.Identity is not null)
        {
            var claimsIdentity = applicationContext.User.Identity as ClaimsIdentity;
            var value = claimsIdentity?.FindFirst(YtgClaimType.UserId)?.Value;

            if (!string.IsNullOrWhiteSpace(value))
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
        }

        return default;
    }
}

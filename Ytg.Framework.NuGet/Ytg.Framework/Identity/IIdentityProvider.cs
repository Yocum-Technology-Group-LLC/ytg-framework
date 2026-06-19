namespace Ytg.Framework.Identity;

public interface IIdentityProvider
{
    T? GetUserId<T>();
    string? GetUserName();
}
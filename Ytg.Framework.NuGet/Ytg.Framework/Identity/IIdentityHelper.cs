using Csla;

namespace Ytg.Framework.Identity;

public interface IIdentityHelper
{
    string? GetUserName(ApplicationContext applicationContext);
    T? GetUserId<T>(ApplicationContext applicationContext);
}

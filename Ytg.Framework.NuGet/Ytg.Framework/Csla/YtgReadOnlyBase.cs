using Csla;
using Ytg.Framework.Identity;

namespace Ytg.Framework.Csla;

public class YtgReadOnlyBase<T, TUserId> : ReadOnlyBase<T>, IYtgReadOnlyBase<TUserId>
     where T : ReadOnlyBase<T>
{
    protected string UserName => new IdentityHelper().GetUserName(ApplicationContext);

    protected TUserId UserId => new IdentityHelper().GetUserId<TUserId>(ApplicationContext);
}
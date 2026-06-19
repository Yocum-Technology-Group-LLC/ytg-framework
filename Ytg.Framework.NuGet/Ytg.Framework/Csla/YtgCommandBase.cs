using Csla;

namespace Ytg.Framework.Csla;

public class YtgCommandBase<T, TUserId> : CommandBase<T>, IYtgCommandBase<TUserId>
    where T : CommandBase<T>
{

}

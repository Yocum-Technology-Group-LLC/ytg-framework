using Csla;

namespace Ytg.Framework.Csla;

/// <summary>
/// This is the Ytg implementation of the <see cref="BusinessBase{T}"></see>
/// in the CSLA framework.  This class must be used, and the Csla.BusinessBase must
/// not be directly used./>/>
/// </summary>
public abstract class YtgBusinessBase<T, TUserId> : YtgEditableBase<T, TUserId>, IYtgBusinessBase<TUserId>
    where T : YtgBusinessBase<T, TUserId>
{
}
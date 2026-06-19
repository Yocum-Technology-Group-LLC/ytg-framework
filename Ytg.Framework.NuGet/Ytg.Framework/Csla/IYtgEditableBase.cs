using Csla;

namespace Ytg.Framework.Csla;

public interface IYtgEditableBase<TUserId> : IBusinessBase
{
    void HandleInjectedBusinessRules();
}

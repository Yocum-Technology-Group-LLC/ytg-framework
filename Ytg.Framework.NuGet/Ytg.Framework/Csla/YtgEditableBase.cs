using Csla;
using Ytg.Framework.Identity;

namespace Ytg.Framework.Csla;

public abstract class YtgEditableBase<T, TUserId> : BusinessBase<T>, IYtgEditableBase<TUserId>
    where T : YtgEditableBase<T, TUserId>
{
    private readonly static object _initializedTypesLock = new object();
    private static readonly HashSet<Type> _initializedTypes = new HashSet<Type>();

    protected virtual void AddInjectedBusinessRules() { }

    public virtual void HandleInjectedBusinessRules()
    {
        lock (_initializedTypesLock)
        {
            var type = this.GetType();

            if (_initializedTypes.Contains(type))
                return;

            _initializedTypes.Add(type);
            this.AddInjectedBusinessRules();
        }
    }

    protected override void OnApplicationContextSet()
    {
        base.OnApplicationContextSet();

        var identityHelper = new IdentityHelper();
        UserName = identityHelper.GetUserName(ApplicationContext);
        UserId = identityHelper.GetUserId<TUserId>(ApplicationContext);
    }

    protected string UserName { get; private set; } = string.Empty;

    protected TUserId UserId { get; private set; } = default!;
}

using Csla;

namespace Ytg.Framework.Rules.CheckExists;

public class CheckExistsCommand<TUserId, TDal>
    : CommandBase<CheckExistsCommand<TUserId, TDal>>, ICheckExistsCommand<TUserId, TDal> where TDal : ICheckExistsDal
{
    public static readonly PropertyInfo<object?> KeyProperty = RegisterProperty<object?>(nameof(Key));
    public object? Key
    {
        get => ReadProperty(KeyProperty);
        internal set => LoadProperty(KeyProperty, value);
    }
    public static readonly PropertyInfo<bool> ExistsProperty = RegisterProperty<bool>(nameof(Exists));
    public bool Exists
    {
        get => ReadProperty(ExistsProperty);
        set => LoadProperty(ExistsProperty, value);
    }

    public ICheckExistsDal CheckExistsDal { get; set; } = null!;

    [Execute]
    private void CheckExists(object key)
    {
        var checkExistsDal = ApplicationContext.GetRequiredService<TDal>();
        Key = key;
        Exists = checkExistsDal.CheckExists(Key);
    }
}

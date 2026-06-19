using Csla;

namespace Ytg.Framework.Csla;

public abstract class YtgCommandFactory
{
    private readonly ApplicationContext _applicationContext;

    public YtgCommandFactory(ApplicationContext applicationContext)
    {
        _applicationContext = applicationContext;
    }

    protected T BuildCommand<T>() where T : CommandBase<T>
    {
        var command = _applicationContext.CreateInstance(typeof(T)) as T;
        return command ?? throw new InvalidOperationException($"Could not create instance of {typeof(T).Name}.");
    }
}

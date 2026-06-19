using static Dapper.SqlMapper;

namespace Ytg.Framework.ConnectionManager;

public class YtgMultiResult : IYtgMultiResult
{
    private readonly GridReader _multi;

    public YtgMultiResult(GridReader multi)
    {
        _multi = multi;
    }

    #region ISqlMultiResult Implementation

    public IEnumerable<T> Read<T>()
    {
        return _multi.Read<T>();
    }

    public Task<IEnumerable<T>> ReadAsync<T>()
    {
        return _multi.ReadAsync<T>();
    }

    public T ReadFirstOrDefault<T>()
    {
        return _multi.ReadFirstOrDefault<T>();
    }

    public Task<T> ReadFirstOrDefaultAsync<T>()
    {
        return _multi.ReadFirstOrDefaultAsync<T>();
    }

    #endregion
}

namespace Ytg.Framework.ConnectionManager;

public interface IYtgMultiResult
{
    IEnumerable<T> Read<T>();
    Task<IEnumerable<T>> ReadAsync<T>();
    T ReadFirstOrDefault<T>();
    Task<T> ReadFirstOrDefaultAsync<T>();
}

using Dapper;

namespace Ytg.Framework.ConnectionManager;

public abstract class YtgDalBase
{
    protected readonly IYtgConnectionManager _connectionManager;

    protected YtgDalBase(IYtgConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    protected async Task<IYtgConnection> CreateOpenConnectionAsync(string connectionStringName = "")
    {
        return await _connectionManager.CreateOpenConnectionAsync(connectionStringName);
    }

    protected IYtgConnection CreateConnection(string connectionStringName = "")
    {
        return _connectionManager.CreateConnection(connectionStringName);
    }

    protected IEnumerable<T> ReadList<T>(IYtgReader reader, Func<IYtgReader, T> readMethod)
    {
        var list = new List<T>();
        while (reader.Read())
        {
            var item = readMethod(reader);

            list.Add(item);
        }

        return list;
    }

    protected async Task<IEnumerable<T>> ReadListAsync<T>(IYtgReader reader, Func<IYtgReader, T> readMethod)
    {
        var list = new List<T>();
        while (await reader.ReadAsync())
        {
            var item = readMethod(reader);

            list.Add(item);
        }

        return list;
    }

    protected virtual void VerifyResult(DynamicParameters parameters)
    {
    }
}

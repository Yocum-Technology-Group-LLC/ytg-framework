using System.Data;

namespace Ytg.Framework.ConnectionManager;

public interface IYtgCommand : IDbCommand
{
    Task<int> ExecuteNonQueryAsync();
    Task<IDataReader> ExecuteReaderAsync();
    Task<object> ExecuteScalarAsync();
}

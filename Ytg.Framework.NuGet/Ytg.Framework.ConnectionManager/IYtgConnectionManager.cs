namespace Ytg.Framework.ConnectionManager;

public interface IYtgConnectionManager
{
    Task<IYtgConnection> CreateOpenConnectionAsync(string connectionStringName = "");
    IYtgConnection CreateOpenConnection(string connectionStringName = "");
    IYtgConnection CreateConnection(string connectionStringName = "");
    int DefaultQueryTimeoutInSeconds { get; }
    string DefaultConnectionStringName { get; }
}
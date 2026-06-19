using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleConnectionManager : ConnectionManagerBase
{
    private readonly string _defaultRefCursorParameterName;

    public OracleConnectionManager(IYtgConfiguration dbConfiguration) : base(dbConfiguration)
    {
        var configuration = dbConfiguration as OracleDatabaseSettings;
        if(configuration is null)
        {
            throw new ArgumentNullException("The OracleDataSettings are not configured properly");
        }

        _defaultRefCursorParameterName = configuration.DefaultRefCursorParameterName;
    }

    public override IYtgConnection CreateConnection(string connectionStringName = "")
    {
        return new OracleManagedConnection(GetConnectionString(connectionStringName), DefaultQueryTimeoutInSeconds, _defaultRefCursorParameterName);
    }

    public override IYtgConnection CreateOpenConnection(string connectionStringName = "")
    {
        var connection = new OracleManagedConnection(DefaultQueryTimeoutInSeconds, _defaultRefCursorParameterName);
        connection.Open(GetConnectionString(connectionStringName));
        return connection;
    }

    public override async Task<IYtgConnection> CreateOpenConnectionAsync(string connectionStringName = "")
    {
        var connection = new OracleManagedConnection(DefaultQueryTimeoutInSeconds, _defaultRefCursorParameterName);
        await connection.OpenAsync(GetConnectionString(connectionStringName));
        return connection;
    }
}
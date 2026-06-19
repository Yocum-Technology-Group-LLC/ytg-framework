using Dapper;
using System.Threading.Tasks;
using Ytg.Framework.ConnectionManager;
using Ytg.Framework.SqlServer.TypeHandlers;

namespace Ytg.Framework.SqlServer;

public class SqlServerConnectionManager : ConnectionManagerBase
{
    public SqlServerConnectionManager(IYtgConfiguration dbConfiguration)
        :base(dbConfiguration)
    {
        SqlMapper.AddTypeHandler(new SqlGeometryTypeHandler());
    }

    public override IYtgConnection CreateConnection(string connectionStringName = "")
    {
        return new SqlServerConnection(GetConnectionString(connectionStringName), DefaultQueryTimeoutInSeconds);
    }

    public override IYtgConnection CreateOpenConnection(string connectionStringName = "")
    {
        var connection = new SqlServerConnection(DefaultQueryTimeoutInSeconds);
        connection.Open(GetConnectionString(connectionStringName));

        return connection;
    }

    public override async Task<IYtgConnection> CreateOpenConnectionAsync(string connectionStringName = "")
    {
        var connection = new SqlServerConnection(DefaultQueryTimeoutInSeconds);
        await connection.OpenAsync(GetConnectionString(connectionStringName));
        return connection;
    }
}
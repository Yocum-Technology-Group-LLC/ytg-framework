using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.SqlServer;

public class SqlServerDalBase : YtgDalBase
{
    public SqlServerDalBase(IYtgConnectionManager connectionManager)
        : base(connectionManager)
    {

    }
}

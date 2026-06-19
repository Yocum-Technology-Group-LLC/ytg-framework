using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleDalBase : YtgDalBase
{
    public OracleDalBase(IYtgConnectionManager connectionManager)
       : base(connectionManager)
    {

    }
}

using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleDatabaseSettings : DatabaseSettings
{
    public OracleDatabaseSettings() : base()
    {

    }

    public string DefaultRefCursorParameterName { get; set; }
}

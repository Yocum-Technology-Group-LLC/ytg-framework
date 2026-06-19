using Oracle.ManagedDataAccess.Client;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleManagedReader : YtgReaderBase
{
    public OracleManagedReader(OracleDataReader reader)
    {
        _reader = reader;
    }
    OracleDataReader InternalReader
    {
        get
        {
            if (_reader is null)
            {
                throw new ArgumentNullException("The OracleDataReader is null!");
            }

            return _reader as OracleDataReader;
        }
    }

    public override async Task NextResultAsync()
    {
        await InternalReader.NextResultAsync();
    }

    public override async Task<bool> ReadAsync()
    {
        return await InternalReader.ReadAsync();
    }
}

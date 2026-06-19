using System;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.SqlServer;

public class SqlServerReader : YtgReaderBase 
{
    public SqlServerReader(SqlDataReader reader)
    {
        _reader = reader;
    }
    SqlDataReader InternalReader
    {
        get
        {
            if(_reader is null)
            {
                throw new ArgumentNullException("The SqlDataReader is null!");
            }

            return _reader as SqlDataReader;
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
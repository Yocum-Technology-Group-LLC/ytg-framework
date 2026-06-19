using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace Ytg.Framework.Oracle;

public class OracleRefCursorParameter : SqlMapper.ICustomQueryParameter
{
    public void AddParameter(IDbCommand command, string name)
    {
        var oracleParameter = new OracleParameter
        {
            ParameterName = name,
            OracleDbType = OracleDbType.RefCursor,
            Direction = ParameterDirection.Output
        };

        command.Parameters.Add(oracleParameter);
    }
}

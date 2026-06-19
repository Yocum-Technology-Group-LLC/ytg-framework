using Oracle.ManagedDataAccess.Client;
using System.Data;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleParameterCollection : YtgParameterCollectionBase
{
    public OracleParameterCollection(OracleCommand command)
    {
        _command = command;
    }
    OracleCommand InternalCommand
    {
        get
        {
            if (_command is null)
            {
                throw new ArgumentNullException("The OracleCommand is null!");
            }
            return _command as OracleCommand;
        }
    }

    public override void AddWithValue(string parameterName, object value)
    {
        var parameter = new OracleParameter(parameterName, value);
        InternalCommand.Parameters.Add(parameter);
    }

    public override void AddWithValue(string parameterName, object value, ParameterDirection direction)
    {
        var parameter = new OracleParameter(parameterName, value);
        parameter.Direction = direction;
        InternalCommand.Parameters.Add(parameter);
    }
}

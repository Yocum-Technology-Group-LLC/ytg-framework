using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.SqlServer;

public class SqlServerParameterCollection : YtgParameterCollectionBase
{
    public SqlServerParameterCollection(SqlCommand command)
    {
        _command = command;
    }
    SqlCommand InternalCommand
    {
        get
        {
            if(_command is null)
            {
                throw new ArgumentNullException("The SqlCommand is null!");
            }
            return _command as SqlCommand;
        }
    }
   
    public override void AddWithValue(string parameterName, object value)
    {
        InternalCommand.Parameters.AddWithValue(parameterName, value);
    }

    public override void AddWithValue(string parameterName, object value, ParameterDirection direction)
    {
        var parameter = new SqlParameter(parameterName, value);
        parameter.Direction = direction;
        InternalCommand.Parameters.Add(parameter);
    }
}
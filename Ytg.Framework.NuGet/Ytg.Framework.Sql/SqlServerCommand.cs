using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.SqlServer;

public class SqlServerCommand : YtgCommandBase
{
    protected static readonly int[] RetriableErrorClasses = { 13, 16, 17, 18, 19, 20, 21, 22, 24 };

    public SqlServerCommand(SqlServerConnection connection)
    {
        _connection = connection;
        var command = _connection.Connection.CreateCommand() as SqlCommand;
        _command = command;
        _parameterCollection = new SqlServerParameterCollection(command);
    }
    SqlCommand InternalCommand
    {
        get
        {
            if (_command is null)
            {
                throw new ArgumentNullException("The SqlCommand is null!");
            }
            return _command as SqlCommand;
        }
    }
    public override async Task<int> ExecuteNonQueryAsync()
    {
        var command = _command as SqlCommand;
        if(command is not null)
        {
            return await command.ExecuteNonQueryAsync();
        }
        else
        {
            throw new ArgumentNullException("The SqlCommand is null!");
        }
    }

    public override IYtgReader ExecuteReader()
    {
        var reader = InternalCommand.ExecuteReader() as SqlDataReader;
        return new SqlServerReader(reader);
    }
    public override IYtgReader ExecuteReader(CommandBehavior behavior)
    {
        var reader = InternalCommand.ExecuteReader(behavior) as SqlDataReader;
        return new SqlServerReader(reader);
    }

    public override async Task<IDataReader> ExecuteReaderAsync()
    {
        var reader = await InternalCommand.ExecuteReaderAsync() as SqlDataReader;
        return new SqlServerReader(reader);
    }

    public override async Task<object> ExecuteScalarAsync()
    {
        bool rebuildConnection = false;

        for (var i = 0; i < MaximumQueryRetries; i++)
        {
            try
            {
                if (rebuildConnection)
                {
                    await _connection.RebuildConnectionAsync();

                    _command.Connection = _connection.Connection as SqlConnection;
                }

                var command = _command as SqlCommand;
                if(command is not null)
                {
                    throw new ArgumentNullException("The SqlCommand is null!");
                }

                return await command.ExecuteScalarAsync();
            }
            catch (SqlException ex)
            {
                if (ex.Errors.Cast<SqlError>().All(e => CanRetry(e)))
                {
                    rebuildConnection = ex.Errors
                        .Cast<SqlError>()
                        .Any(e => e.Class >= 20);

                    continue;
                }

                throw;
            }
        }

        throw new MaximumQueryRetriesException("Maximum retries reached.");
    }

    public bool CanRetry(SqlError error)
    {
        return RetriableErrorClasses.Contains(error.Class);
    }
}
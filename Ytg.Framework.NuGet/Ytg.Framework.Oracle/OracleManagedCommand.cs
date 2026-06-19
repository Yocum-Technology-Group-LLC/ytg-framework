using Oracle.ManagedDataAccess.Client;
using System.Data;
using Ytg.Framework.ConnectionManager;

namespace Ytg.Framework.Oracle;

public class OracleManagedCommand : YtgCommandBase
{
    HashSet<int> _retriableErrorCodes = new HashSet<int>
    {
        03113, // "end-of-file on communication channel"
        03135, // "connection lost contact"
        12541, // "TNS:no listener"
        12543, // "TNS:destination host unreachable"
        12560, // "TNS: Protocol Adapter Error"
        01089, // "Immediate Shutdown In Progress"
        01013, // "User Requested Cancel of Current Operation"
        01555, // "Snapshot Too Old"
        02049, // "Timeout: Distributed Transaction Waiting for Lock"
        04031, // "Unable to Allocate n Bytes of Shared Memory"
        12170 // "TNS:Connect Timeout Occurred"
    };

    HashSet<int> _rebuildConnectionErrorCodes = new HashSet<int>
    {
        03113, // "end-of-file on communication channel"
        03114, // "Not Connected to Oracle"
        03135, // "Connection Lost Contact"
        12541, // "TNS: No Listener:"
        12547, // "TNS: Lost Contact"
        12570, // "TNS: Packet Reader Failure"
        12583, // "TNS: No Reader:"
        01012 // "Not Logged On"
    };

    public OracleManagedCommand(OracleManagedConnection connection)
    {
        _connection = connection;
        var command = _connection.Connection.CreateCommand() as OracleCommand;
        _command = command;
    }
    OracleCommand InternalCommand
    {
        get
        {
            if(_command is null )
            {
                throw new ArgumentNullException("The OracleCommand is null!!");
            }

            return _command as OracleCommand;
        }
    }
    public override async Task<int> ExecuteNonQueryAsync()
    {
        return await InternalCommand.ExecuteNonQueryAsync();
    }

    public override IYtgReader ExecuteReader()
    {
        var reader = InternalCommand.ExecuteReader() as OracleDataReader;
        return new OracleManagedReader(reader);
    }
    public override IYtgReader ExecuteReader(CommandBehavior behavior)
    {
        var reader = InternalCommand.ExecuteReader(behavior) as OracleDataReader;
        return new OracleManagedReader(reader);
    }

    public override async Task<IDataReader> ExecuteReaderAsync()
    {
        var reader = await InternalCommand.ExecuteReaderAsync() as OracleDataReader;
        return new OracleManagedReader(reader);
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

                    _command.Connection = _connection.Connection as OracleConnection;
                }

                return await InternalCommand.ExecuteScalarAsync();
            }
            catch (OracleException ex)
            {
                if (ex.Errors.Cast<OracleError>().All(e => CanRetry(e)))
                {
                    rebuildConnection = ex.Errors
                        .Cast<OracleError>()
                        .Any(e => _rebuildConnectionErrorCodes.Contains(e.Number));

                    continue;
                }

                throw;
            }
        }

        throw new MaximumQueryRetriesException("Maximum retries reached.");
    }

    public bool CanRetry(OracleError error)
    {
        return _retriableErrorCodes.Contains(error.Number);
    }
}

using System.Data;

namespace Ytg.Framework.ConnectionManager;

public abstract class YtgCommandBase : IDisposable, IYtgCommand
{
    protected static readonly int MaximumQueryRetries = 5;
    
    protected IYtgConnection? _connection;
    protected IDbCommand _command;
    protected IYtgParameterCollection? _parameterCollection;

    public YtgCommandBase()
    {
        
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_command is not null)
                _command.Dispose();
        }
    }
    public string CommandText
    {
        get 
        { 
            return _command?.CommandText ?? string.Empty; 
        }
        set 
        {
            if (_command is not null)
            {
                _command.CommandText = value;
            }
        }
    }
    public int CommandTimeout
    {
        get
        {
            return _command.CommandTimeout;
        }
        set
        {
            _command.CommandTimeout = value;
        }
    }
    public CommandType CommandType
    {
        get
        {
            return _command.CommandType;
        }
        set
        {
            _command.CommandType = value;
        }
    }
    public IDbConnection Connection
    {
        get
        {
            return _connection?.Connection;
        }
        set
        {
            if (_connection is not null)
            {
                _connection.Connection = value;
            }
        }
    }
    public IDataParameterCollection Parameters
    {
        get
        {
            return _parameterCollection;
        }
    }
    public IDbTransaction Transaction
    {
        get
        {
            return _command?.Transaction;
        }
        set
        {
            if (_command is not null)
            {
                _command.Transaction = value;
            }
        }
    }
    public UpdateRowSource UpdatedRowSource
    {
        get
        {
            return _command?.UpdatedRowSource ?? default(UpdateRowSource);
        }
        set
        {
            if(_command is not null)
            {
                _command.UpdatedRowSource = value;
            }
        }
    }
    public int ExecuteNonQuery()
    {
        return _command.ExecuteNonQuery();
    }
    public abstract Task<int> ExecuteNonQueryAsync();
    public abstract Task<IDataReader> ExecuteReaderAsync();
    public abstract IDataReader ExecuteReader();
    public abstract IDataReader ExecuteReader(CommandBehavior behavior);
    public object ExecuteScalar()
    {
        return _command.ExecuteScalar();
    }
    public abstract Task<object> ExecuteScalarAsync();
    public void Cancel()
    {
        _command.Cancel();
    }
    public IDbDataParameter CreateParameter()
    {
        return _command.CreateParameter();
    }
    public void Prepare()
    {
        _command.Prepare();
    }
}

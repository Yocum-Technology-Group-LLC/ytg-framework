using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using Ytg.Framework.ConnectionManager;
using Ytg.Framework.Csla;

namespace Ytg.Framework.Oracle;

public class OracleManagedConnection : YtgConnectionBase
{
    private readonly string _refCursorParameterName;

    public OracleManagedConnection(int sqlQueryTimeoutInSeconds, 
        string refCursorParameterName) : base(sqlQueryTimeoutInSeconds)
    {
        _connection = new OracleConnection();
        _refCursorParameterName = refCursorParameterName;
    }

    public OracleManagedConnection(string connectionString, 
        int sqlQueryTimeoutInSeconds,
        string refCursorParameterName)
        : base(connectionString, sqlQueryTimeoutInSeconds)
    {
        _connection = new OracleConnection();
        _connection.ConnectionString = connectionString;
        _refCursorParameterName = refCursorParameterName;
    }

    public override async Task RebuildConnectionAsync()
    {
        //Get the exact connection string currently in use...
        string connectionString = _connection.ConnectionString;

        if (_connection is not null)
        {
            _connection.Dispose();
            _connection = null;
        }

        _connection = new OracleConnection(connectionString);

        await this.OpenAsync(connectionString);
    }

    public override IDbConnection Connection
    {
        get { return _connection; }
        set
        {
            _connection = value;
        }
    }

    public override async Task OpenAsync(string connectionString)
    {
        var sqlConnection = _connection as OracleConnection;
        if (sqlConnection.State != ConnectionState.Open)
        {
            sqlConnection.ConnectionString = connectionString;
            await sqlConnection.OpenAsync();
        }
    }

    public override Task ExecAsync(string storedProcedureName, DynamicParameters parameters)
    {
        return _connection.ExecuteAsync(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }

    public override Task<IEnumerable<T>> ExecAsync<T>(string storedProcedureName, DynamicParameters parameters)
    {
        return _connection.QueryAsync<T>(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }

    public override void Exec(string storedProcedureName, DynamicParameters parameters)
    {
        _connection.Execute(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }

    public override IEnumerable<T> Exec<T>(string storedProcedureName, DynamicParameters parameters)
    {
        return _connection.Query<T>(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }
    public override async Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName, PaginationDto param)
    {
        using (var multi = await _connection.QueryMultipleAsync(
            storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: param).ConfigureAwait(false))
        {
            var results = await multi.ReadAsync<T>().ConfigureAwait(false);
            param.TotalResults = results.Count();
            return new PaginationPayloadDto<T>
            {
                PaginationObject = param,
                Results = results.ToList(),
            };
        }
    }
    public override async Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName,
        PaginationOptions pagination, DynamicParameters? extraParams = null)
    {
        var allParams = new DynamicParameters(pagination);
        if (extraParams is not null)
        {
            allParams.AddDynamicParams(extraParams);
        }

        using (var reader = await _connection.ExecuteReaderAsync(
            storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: allParams).ConfigureAwait(false))
        {
            return ExecPaginatedInternal<T>(reader, pagination);
        }
    }
    public override PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName, PaginationDto param)
    {
        using (var multi = _connection.QueryMultiple(
            storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: param))
        {
            var results = multi.Read<T>();
            param.TotalResults = results.Count();
            return new PaginationPayloadDto<T>
            {
                PaginationObject = param,
                Results = results.ToList(),
            };
        }
    }
    public override PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName, PaginationOptions pagination, DynamicParameters? extraParams = null)
    {
        var allParams = new DynamicParameters(pagination);
        if (extraParams is not null)
        {
            allParams.AddDynamicParams(extraParams);
        }

        using (var reader = _connection.ExecuteReader(
            storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: allParams))
        {
            return ExecPaginatedInternal<T>(reader, pagination);
        }
    }

    public override Task<T> ExecFirstOrDefaultAsync<T>(string storedProcedureName, DynamicParameters parameters)
    {
        return _connection.QueryFirstOrDefaultAsync<T>(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }

    public override T ExecFirstOrDefault<T>(string storedProcedureName, DynamicParameters parameters)
    {
        return _connection.QueryFirstOrDefault<T>(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);
    }
    public override async Task<IYtgMultiResult> QueryMultipleAsync(string storedProcedureName, DynamicParameters parameters)
    {
        var multi = await Connection.QueryMultipleAsync(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);

        return new YtgMultiResult(multi);
    }

    public override IYtgMultiResult QueryMultiple(string storedProcedureName, DynamicParameters parameters)
    {
        var multi = Connection.QueryMultiple(storedProcedureName,
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _sqlQueryTimeoutInSeconds,
            param: parameters);

        return new YtgMultiResult(multi);
    }
}

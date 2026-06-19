using Dapper;
using System.Data;
using Ytg.Framework.Csla;

namespace Ytg.Framework.ConnectionManager;

public abstract class YtgConnectionBase : IYtgConnection, IDisposable
{
    protected readonly int _sqlQueryTimeoutInSeconds;
    protected readonly string _connectionString;
    protected IDbConnection? _connection;

    public YtgConnectionBase(int sqlQueryTimeoutInSeconds)
    {
        _sqlQueryTimeoutInSeconds = sqlQueryTimeoutInSeconds;
        _connectionString = string.Empty;
    }
    public YtgConnectionBase(string connectionString,
                             int sqlQueryTimeoutInSeconds)
    {
        _sqlQueryTimeoutInSeconds = sqlQueryTimeoutInSeconds;
        _connectionString = connectionString;
    }

    public abstract IDbConnection Connection { get; set; }

    public void Open(string connectionString)
    {
        if (_connection is null)
        {
            throw new InvalidOperationException("Connection has not been initialized.");
        }

        _connection.ConnectionString = connectionString;
        _connection.Open();
    }
    public abstract Task RebuildConnectionAsync();
    
    public abstract Task OpenAsync(string connectionString);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection?.Dispose();
        }
    }
    public abstract Task ExecAsync(string storedProcedureName, DynamicParameters parameters);
    public abstract Task<IEnumerable<T>> ExecAsync<T>(string storedProcedureName, DynamicParameters parameters);
    public abstract void Exec(string storedProcedureName, DynamicParameters parameters);
    public abstract IEnumerable<T> Exec<T>(string storedProcedureName, DynamicParameters parameters);

    public abstract Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName,
        PaginationDto param);
    public abstract Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName,
        PaginationOptions pagination, DynamicParameters? extraParams = null);

    public abstract PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName,
        PaginationDto param);
    public abstract PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName,
        PaginationOptions pagination, DynamicParameters? extraParams = null);

    protected PaginationPayloadDto<T> ExecPaginatedInternal<T>(IDataReader reader, 
        PaginationOptions pagination)
    {
        var tParser = reader.GetRowParser<T>();
        var totalResultsParser = reader.GetRowParser<TotalResultsRecord>();
        var results = new List<T>();
        int? totalResults = null;

        while (reader.Read())
        {
            if (!totalResults.HasValue)
            {
                totalResults = totalResultsParser(reader).Pagination_TotalResults;
            }

            results.Add(tParser(reader));
        }

        return
            new PaginationPayloadDto<T>
            {
                PaginationObject =
                    new PaginationDto
                    {
                        PageNumber = pagination.PageNumber,
                        PageSize = pagination.PageSize,
                        TotalResults = totalResults ?? 0,

                        // TODO: Make sure this isn't necessary and remove it
                        // We should only use the payload's Results
                        Results = results
                            .Select(r => (object)r)
                            .ToList(),
                    },
                Results = results,
            };
    }
    public abstract Task<T> ExecFirstOrDefaultAsync<T>(string storedProcedureName, DynamicParameters parameters);
    public abstract T ExecFirstOrDefault<T>(string storedProcedureName, DynamicParameters parameters);
    public abstract Task<IYtgMultiResult> QueryMultipleAsync(string storedProcedureName, DynamicParameters parameters);
    public abstract IYtgMultiResult QueryMultiple(string storedProcedureName, DynamicParameters parameters);
}

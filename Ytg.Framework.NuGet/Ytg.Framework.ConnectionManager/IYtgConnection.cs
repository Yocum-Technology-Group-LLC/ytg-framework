using Dapper;
using System.Data;
using Ytg.Framework.Csla;

namespace Ytg.Framework.ConnectionManager;

public interface IYtgConnection : IDisposable
{
    Task RebuildConnectionAsync();
    IDbConnection Connection { get; set; }

    Task ExecAsync(string storedProcedureName, DynamicParameters parameters);
    void Exec(string storedProcedureName, DynamicParameters parameters);
    Task<IEnumerable<T>> ExecAsync<T>(string storedProcedureName, DynamicParameters parameters);
    IEnumerable<T> Exec<T>(string storedProcedureName, DynamicParameters parameters);
    Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName, PaginationDto param);
    PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName, PaginationDto param);
    Task<PaginationPayloadDto<T>> ExecPaginatedAsync<T>(string storedProcedureName, PaginationOptions pagination, DynamicParameters? extraParams = null);
    PaginationPayloadDto<T> ExecPaginated<T>(string storedProcedureName, PaginationOptions pagination, DynamicParameters? extraParams = null);
    Task<T> ExecFirstOrDefaultAsync<T>(string storedProcedureName, DynamicParameters parameters);
    T ExecFirstOrDefault<T>(string storedProcedureName, DynamicParameters parameters);
    Task<IYtgMultiResult> QueryMultipleAsync(string storedProcedureName, DynamicParameters parameters);
    IYtgMultiResult QueryMultiple(string storedProcedureName, DynamicParameters parameters);
}
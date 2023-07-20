using BuildingBlocks.Domain.Models.Response;
using System.Data;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

public interface ICreateUpdateQuery
{
    int CreateOrUpdate<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType = CommandType.StoredProcedure);
    Task<int> CreateOrUpdateAsync<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure);
    Task<SpResponse> CreateOrUpdateAsyncWithResult<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure);
}
   
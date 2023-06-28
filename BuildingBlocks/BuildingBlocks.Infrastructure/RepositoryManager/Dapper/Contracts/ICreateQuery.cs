using System.Data;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

public interface ICreateUpdateQuery
{
    int Create<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType);
    Task<int> CreateAsync<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = null);
    Task<int> CreateAsync<T>(string query, T? obj, int queryResult, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType);
    Task<(int, string)> ValidateAsync<T>(string query, T? obj, CommandType? commandType, IDbTransaction? dbTransaction = null, int? timeout = null);
    Task<(int, string?, bool?)> CreateAsyncWithResult<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure);
}

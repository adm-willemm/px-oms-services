using BuildingBlocks.Domain.Models.Response;
using System.Data;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

public interface ICreateUpdateQuery
{
    int Create<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType = CommandType.StoredProcedure);
    Task<int> CreateAsync<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure);
    Task<int> CreateAsync<T>(string query, T? obj, int queryResult, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType = CommandType.StoredProcedure);
    Task<(int, string)> ValidateAsync<T>(string query, T? obj, CommandType? commandType = CommandType.StoredProcedure, IDbTransaction? dbTransaction = null, int? timeout = null);
    Task<SpResponse> CreateAsyncWithResult<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure);
}

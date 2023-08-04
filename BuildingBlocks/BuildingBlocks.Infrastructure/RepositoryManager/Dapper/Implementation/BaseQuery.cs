using Azure;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Reflection;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;

public class BaseQuery : ICreateUpdateQuery, IGetQuery
{
    private readonly IDbConnection _db;

    public static IDbConnection CreateConnection(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("oms-wms-conn");
        return new SqlConnection(connectionString);
    }
    public BaseQuery(IConfiguration configuration) 
    {
        _db = CreateConnection(configuration);
    }

    public T? Get<T>(string query, T? obj, CommandType? commandType)
    {
        return _db.QueryFirstOrDefault<T?>(query, obj, commandType: commandType);
    }

    public Task<T?> GetAsync<T>(string query, object? obj, CommandType? commandType)
    {
        return _db.QueryFirstOrDefaultAsync<T?>(query, obj, commandType: commandType);
    }
    public IEnumerable<T> GetAll<T>(string query, T? obj, int? timeout, CommandType? commandType)
    {
        var param = new DynamicParameters();
        LoadProps(obj, param);
        return _db.Query<T>(query, param, commandTimeout: timeout, commandType: commandType);
    }

    public Task<IEnumerable<T?>> GetAllAsync<T>(string query, object? obj, CommandType? commandType)
    {
        var param = new DynamicParameters(); 
        LoadProps(obj, param);
        return _db.QueryAsync<T?>(query, obj, commandType: commandType);
    }

    public Task<IEnumerable<T?>> GetFilterAsync<T>(string query, object? obj, CommandType? commandType, bool includeSortProp = false)
    {
        var param = new DynamicParameters(); 
        LoadProps(obj, param, includeSortProp);
        return _db.QueryAsync<T?>(query, param, commandType: commandType);
    }
    public async Task<T> GetGenericTypeAsync<T>(string query, object? obj, CommandType? commandType)
    { 
        return (T)await _db.QueryAsync<T>(query, obj, commandType: commandType);
    }
    public Task<SqlMapper.GridReader> GetMultipleAsync(string query, object? obj, CommandType? commandType)
    {
        return _db.QueryMultipleAsync(query, obj, commandType: commandType);
    }

    public IEnumerable<T1> GetAllAsync<T1, T2>(string query, Func<T1, T2, T1> map, object? obj, CommandType? commandType, string splitter)
    {
        return _db.Query(query, map,
        commandType: commandType,
        param: obj,
        splitOn: splitter);
    } 
    public int CreateOrUpdate<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType)
    {
        return _db.Execute(query, obj, dbTransaction, timeout, commandType);
    }

    public async Task<SpResponse> CreateOrUpdateAsyncWithResult<T>(string query, T? obj, IDbTransaction? dbTransaction = null, int? timeout = null, CommandType? commandType = CommandType.StoredProcedure)
    {
        try
        {
            var response = new SpResponse(); 
            var param = new DynamicParameters();

            if (obj is not null)
            {
                foreach (PropertyInfo p in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    param.Add("@" + p.Name, p.GetValue(obj));
                }
                param.Add("@code", response.Code, null, ParameterDirection.InputOutput);
                param.Add("@message", response.Message, null, ParameterDirection.InputOutput, 500);
                param.Add("@success", response.Success, null, ParameterDirection.InputOutput); 
                param.Add("@data", response.Data, null, ParameterDirection.InputOutput, 500);  
            }

            int exec = await _db.ExecuteAsync(query, param, dbTransaction, timeout, commandType);

            response.Code = param.Get<int>("@code"); 
            response.Message = param.Get<string>("@message");
            response.Success = param.Get<bool>("@success");
            response.Data = param.Get<object>("@data");  

            return response;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public Task<int> CreateOrUpdateAsync<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType)
    {
        return _db.ExecuteAsync(query, obj, dbTransaction, timeout, commandType);
    }
    public T GetSingle<T>(string query, T? obj, IDbTransaction? dbTransaction, int? timeout, CommandType? commandType)
    {
        return _db.QuerySingle(query, obj, dbTransaction, timeout, commandType);
    }

    private static void LoadProps<T>(T? obj, DynamicParameters param, bool includeSort = false)
    {
        if (obj.IsNotNull())
        {
            PropertyInfo[] properties = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // If SortBy is the last property, loop until the second to last property
            int propertiesCount = properties.Length;
            for (int i = 0; i < propertiesCount - (includeSort ? 0 : 1); i++)
            {
                PropertyInfo p = properties[i];
                param.Add("@" + p.Name, p.GetValue(obj));
            }

            // Add SortBy, assuming it's the last property
            //PropertyInfo sortByProperty = properties[propertiesCount - 1];
            //param.Add("@" + sortByProperty.Name, sortByProperty.GetValue(obj));
        }
    }

    private static void LoadProps<T>(T? obj, DynamicParameters param)
    {
        if (obj.IsNotNull())
        {
            foreach (PropertyInfo p in obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                param.Add("@" + p.Name, p.GetValue(obj));
            }
        }
    }
}
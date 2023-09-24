using MongoDB.Bson;
using MongoDB.Driver;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Mongo
{
    public interface IMongoRepository
    {
        Task CreateCollectionAsync(string collectionName);
        Task DeleteAsync<T>(FilterDefinition<T> filter);
        Task DeleteAsync<T>(FilterDefinition<T> filter, bool deleteOne);
        Task DeleteAsync<T>(FilterDefinition<T> filter, bool deleteOne, IClientSessionHandle session);
        Task DeleteAsync<T>(FilterDefinition<T> filter, IClientSessionHandle session);
        void Dispose();
        IMongoCollection<T> GetCollection<T>();
        IMongoCollection<T> GetCollectionData<T>(string collectionName); 
        Task<T> GetDocumentAsync<T>(FilterDefinition<T> filter);
        Task<T> GetDocumentAsync<T>(string collectionName, FilterDefinition<T> filter);
        Task<List<T>> GetDocumentsAsync<T>(FilterDefinition<T> filter);
        Task<List<T>> GetDocumentsAsync<T>(string collectionName, FilterDefinition<T> filter);
        BsonDocument Insert<T>(BsonDocument document);
        BsonDocument Insert<T>(BsonDocument document, IClientSessionHandle session);
        Task<List<BsonDocument>> InsertAsync<T>(string collectionName, List<BsonDocument> documents);
        Task<List<BsonDocument>> InsertAsync<T>(string collectionName, List<BsonDocument> documents, IClientSessionHandle session);
        Task<List<T>> InsertAsync<T>(List<T> documents);
        Task<List<T>> InsertAsync<T>(List<T> documents, IClientSessionHandle session);
        Task<List<T>> InsertAsync<T>(string collectionName, List<T> documents);
        Task<List<T>> InsertAsync<T>(string collectionName, List<T> documents, IClientSessionHandle session);
        Task<T> InsertAsync<T>(string collectionName, T document);
        Task<T> InsertAsync<T>(string collectionName, T document, IClientSessionHandle session);
        Task<T> InsertAsync<T>(T document);
        Task<T> InsertAsync<T>(T document, IClientSessionHandle session);
        //IMongoClient CreateMongoClient();
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties);
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne);
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, bool isUpsert);
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, bool isUpsert, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, bool isUpsert);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, bool isUpsert, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, IClientSessionHandle session);
        Task UpdateAsync<T>(FilterDefinition<T> filter, UpdateDefinition<T> property, bool updateOne, bool isUpsert, IClientSessionHandle session);
        //Task UpdateAsync<T>(FilterDefinition<T> filter, UpdateDefinition<T> property, bool updateOne, bool isUpsert);
        Task<bool> UpdateRecordAsync<T>(ObjectId id, T record);
    }

}

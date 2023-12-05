using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections;

namespace BuildingBlocks.Infrastructure.RepositoryManager.Mongo
{

    public class MongoRepository : IMongoRepository
    {
        private readonly IMongoDatabase _db;

        public MongoRepository(IMongoDatabase database)
        {
            _db = database;
        }
        public async Task CreateCollectionData(string collectionName)
        {
            await _db.CreateCollectionAsync(collectionName);
        }
        public async Task CreateCollection(string collectionName)
        {
            await _db.CreateCollectionAsync(collectionName);
        }

        public IMongoCollection<T> GetCollectionData<T>(string collectionName)
        {
            return _db.GetCollection<T>(collectionName);  
        }
        public IMongoCollection<T> GetCollection<T>()
        {
            return GetCollectionData<T>(typeof(T).Name); 
        }

        public async Task CreateCollectionAsync(string collectionName) 
        {
            await _db.CreateCollectionAsync(collectionName);
        }

        public async Task DeleteAsync<T>(FilterDefinition<T> filter)
        {
            var collection = GetCollectionData<T>(typeof(T).Name);
            await collection.DeleteOneAsync(filter);
        }

        public async Task DeleteAsync<T>(FilterDefinition<T> filter, bool deleteOne)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            if (deleteOne) 
            {
                await _collection.DeleteOneAsync(filter);
            }
            else
            {
                await _collection.DeleteManyAsync(filter);
            }
        }

        public async Task DeleteAsync<T>(FilterDefinition<T> filter, bool deleteOne, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            if (deleteOne)
            {
                await _collection.DeleteOneAsync(session, filter);
            }
            else
            {
                await _collection.DeleteManyAsync(session, filter);
            }
        }

        public async Task DeleteAsync<T>(FilterDefinition<T> filter, IClientSessionHandle session)
        {
            await DeleteAsync(filter, false, session);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public async Task<T> GetDocumentAsync<T>(FilterDefinition<T> filter)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            var cursor = await _collection.FindAsync(filter);
            return await cursor.FirstOrDefaultAsync();
        }

        public async Task<T> GetDocumentAsync<T>(string collectionName, FilterDefinition<T> filter)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            var collection = _collection.Database.GetCollection<T>(collectionName);
            var cursor = await collection.FindAsync(filter);
            return await cursor.FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetDocumentsAsync<T>(FilterDefinition<T> filter)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            var cursor = await _collection.FindAsync(filter);
            return await cursor.ToListAsync();
        }

        public async Task<List<T>> GetDocumentsAsync<T>(string collectionName, FilterDefinition<T> filter)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            var cursor = await _collection.FindAsync(filter);
            return await cursor.ToListAsync();
        }

        public BsonDocument Insert<T>(BsonDocument document)
        {
            var _collection = GetCollectionData<BsonDocument>(typeof(T).Name);
            _collection.InsertOne(document);
            return document;
        }

        public BsonDocument Insert<T>(BsonDocument document, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<BsonDocument>(typeof(T).Name);
            _collection.InsertOne(session, document);
            return document;
        }

        public async Task<List<BsonDocument>> InsertAsync<T>(string collectionName, List<BsonDocument> documents)
        {
            var _collection = GetCollectionData<BsonDocument>(typeof(T).Name);
            await _collection.InsertManyAsync(documents);
            return documents;
        } 

        public async Task<List<BsonDocument>> InsertAsync<T>(string collectionName, List<BsonDocument> documents, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<BsonDocument>(typeof(T).Name);
            await _collection.InsertManyAsync(session, documents);
            return documents; 
        }

        public async Task<List<T>> InsertAsync<T>(List<T> documents)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertManyAsync(documents); 
            return documents;
        }

        public async Task<List<T>> InsertAsync<T>(List<T> documents, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertManyAsync(session, documents);
            return documents;
        }

        public async Task<List<T>> InsertAsync<T>(string collectionName, List<T> documents)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertManyAsync(documents);
            return documents;
        }

        public async Task<List<T>> InsertAsync<T>(string collectionName, List<T> documents, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertManyAsync(session, documents);
            return documents;
        }

        public async Task<T> InsertAsync<T>(string collectionName, T document)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertOneAsync(document);
            return document;
        }

        public async Task<T> InsertAsync<T>(string collectionName, T document, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.InsertOneAsync(session, document);
            return document;
        }

        public async Task<T> InsertAsync<T>(T document)
        {
            return await InsertAsync(typeof(T).Name, document);
        }

        public async Task<T> InsertAsync<T>(T document, IClientSessionHandle session)
        {
            return await InsertAsync(typeof(T).Name, document, session);
        }


        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties)
        {
            var update = Builders<T>.Update;
            var updateDefinition = update.Combine(properties.Select(prop => update.Set(prop.Key, prop.Value)));
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.UpdateManyAsync(filter, updateDefinition);
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update;
                var updateDefinition = update.Combine(properties.Select(prop => update.Set(prop.Key, prop.Value)));
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(filter, updateDefinition);
            }
            else
            {
                await UpdateAsync(filter, properties);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, bool isUpsert)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update;
                var updateDefinition = update.Combine(properties.Select(prop => update.Set(prop.Key, prop.Value)));
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(filter, updateDefinition, new UpdateOptions { IsUpsert = isUpsert });
            }
            else
            {
                await UpdateAsync(filter, properties, isUpsert);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, bool isUpsert, IClientSessionHandle session)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update;
                var updateDefinition = update.Combine(properties.Select(prop => update.Set(prop.Key, prop.Value)));
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(session, filter, updateDefinition, new UpdateOptions { IsUpsert = isUpsert });
            }
            else
            {
                await UpdateAsync(filter, properties, isUpsert, session);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, bool updateOne, IClientSessionHandle session)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update;
                var updateDefinition = update.Combine(properties.Select(prop => update.Set(prop.Key, prop.Value)));
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(session, filter, updateDefinition);
            }
            else
            {
                await UpdateAsync(filter, properties, session);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, Dictionary<string, object> properties, IClientSessionHandle session)
        {
            await UpdateAsync(filter, properties, false, session);
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property)
        {
            var update = Builders<T>.Update.Set(property.Key, property.Value);
            var _collection = GetCollectionData<T>(typeof(T).Name);
            await _collection.UpdateManyAsync(filter, update);
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update.Set(property.Key, property.Value);
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateManyAsync(filter, update);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, bool isUpsert)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update.Set(property.Key, property.Value);
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = isUpsert });
            }
            else
            {
                await UpdateAsync(filter, property, isUpsert);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, bool isUpsert, IClientSessionHandle session)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update.Set(property.Key, property.Value);
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(session, filter, update, new UpdateOptions { IsUpsert = isUpsert });
            }
            else
            {
                await UpdateAsync(filter, property, isUpsert, session);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, bool updateOne, IClientSessionHandle session)
        {
            if (updateOne)
            {
                var update = Builders<T>.Update.Set(property.Key, property.Value);
                var _collection = GetCollectionData<T>(typeof(T).Name);
                await _collection.UpdateOneAsync(session, filter, update);
            }
            else
            {
                await UpdateAsync(filter, property, session);
            }
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, KeyValuePair<string, object> property, IClientSessionHandle session)
        {
            await UpdateAsync(filter, property, false, session);
        }

        public async Task UpdateAsync<T>(FilterDefinition<T> filter, UpdateDefinition<T> property, bool updateOne, bool isUpsert, IClientSessionHandle session)
        {
            var _collection = GetCollectionData<T>(typeof(T).Name);
            if (updateOne)
            {
                await _collection.UpdateOneAsync(session, filter, property, new UpdateOptions { IsUpsert = isUpsert });
            }
            else
            {
                await _collection.UpdateManyAsync(session, filter, property, new UpdateOptions { IsUpsert = isUpsert });
            }
        }

        //public async Task UpdateAsync<T>(FilterDefinition<T> filter, UpdateDefinition<T> property, bool updateOne, bool isUpsert)
        //{
        //    var _collection = GetCollectionData<T>(typeof(T).Name);
        //    if (updateOne)
        //    {
        //        await _collection.UpdateOneAsync(filter, property, new UpdateOptions { IsUpsert = isUpsert });
        //    }
        //    else
        //    {
        //        await UpdateRecordAsync(_collection._ property, isUpsert);
        //    }
        //}

        public async Task<bool> UpdateRecordAsync<T>(ObjectId id, T record)
        {
            var filter = Builders<T>.Filter.Eq("_id", id);
            var _collection = GetCollectionData<T>(typeof(T).Name);
            var updateAction = await _collection.ReplaceOneAsync(filter, record, new ReplaceOptions { IsUpsert = false });

            return updateAction.IsModifiedCountAvailable;
        }
    }
}

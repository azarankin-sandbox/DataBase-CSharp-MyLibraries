using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
namespace DataBaseHttpClientOOP_Libarary
{
    public class MongoDb
    {
        private string MongoConnectionString { get { return _mongoConnectionString; }
            set { _mongoConnectionString = value; ConnectionReset(); } }
        private string DatabaseString { get { return _databaseString; }
            set { _databaseString = value; ConnectionReset(); } }
        private string CollectionString { get { return _collectionString; }
            set { _collectionString = value; if(MongoConnection != null && Database != null) DBCollection = Database?.GetCollection<BsonDocument>(CollectionString); }
        }

        private MongoClient MongoConnection { get; set; }
        private IMongoDatabase Database { get; set; }
        private IMongoCollection<BsonDocument> DBCollection { get; set; }

        private string _mongoConnectionString; //= "mongodb://localhost:27017/?readPreference=primary&appname=MongoDB%20Compass&directConnection=true&ssl=false";
        private string _databaseString;// = "university";
        private string _collectionString;// = "Students";

        //public MongoDb() => ConnectionOpen(); //to delete default value
        public MongoDb(string connectionString, string databaseString, string collectionString)
        {
            (_mongoConnectionString, _databaseString, _collectionString) = (connectionString, databaseString, collectionString);
            ConnectionOpen();
        }
        ~MongoDb() => ConnectionClsoe();

        public void SetMongoConnection(string mongoConnectionString) => MongoConnectionString = mongoConnectionString;
        public void SetDatabase(string databaseString) => DatabaseString = databaseString;
        public void SetCollection(string collectionString) => CollectionString = collectionString;
        public List<BsonDocument> FindAll() => DBCollection.Find(new BsonDocument()).ToListAsync().Result;
        public void InsertOne(BsonDocument document) => DBCollection?.InsertOne(document);
        public void DeleteOne(FilterDefinition<BsonDocument> filter) => DBCollection?.DeleteOne(filter);
        public void DeleteMany(FilterDefinition<BsonDocument> filter) => DBCollection?.DeleteMany(filter);
        public void UpdateOne(FilterDefinition<BsonDocument> filter, UpdateDefinition<BsonDocument> update) => DBCollection?.UpdateOne(filter, update);
        public void ConnectionClsoe()
        {
            MongoConnection = null;
            Database = null;
            DBCollection = null;
        }
        public void GetAll() { Console.WriteLine("Total list print"); foreach (BsonDocument doc in FindAll()) { Console.WriteLine(doc); } }

        private void ConnectionOpen()
        {
            MongoConnection = new MongoClient(MongoConnectionString);
            Database = MongoConnection?.GetDatabase(DatabaseString);
            DBCollection = Database?.GetCollection<BsonDocument>(CollectionString);
        }
        private void ConnectionReset()
        {
            if (MongoConnection != null && Database != null && DBCollection != null && MongoConnectionString != null && DatabaseString != null && CollectionString != null)
                { ConnectionClsoe(); ConnectionOpen(); } 
        }
    }
}


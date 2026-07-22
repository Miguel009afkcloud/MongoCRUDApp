using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Driver;

namespace MongoCRUDApp
{
    public static class MongoDBConnection
    {
        private static readonly IMongoClient _client;
        private static readonly IMongoDatabase _database;

        static MongoDBConnection()
        {
            _client = new MongoClient("mongodb://localhost:27017");
            _database = _client.GetDatabase("LojaDB");
        }
        public static IMongoCollection<Produto> GetProdutosCollection()
        {
            return _database.GetCollection<Produto>("Produtos");
        }
    }
}

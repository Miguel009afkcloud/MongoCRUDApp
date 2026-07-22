using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Driver;

namespace MongoCRUDApp
{
    public class ProdutoService
    {
        private readonly IMongoCollection<Produto> _produtos;

        public ProdutoService()
        {
            _produtos = MongoDBConnection.GetProdutosCollection();
        }

        // Create
        public void Inserir(Produto produto)
        {
            _produtos.InsertOne(produto);
        }
        // Read (todos)
        public List<Produto> ListarTodos()
        {
            return _produtos.Find(produto => true).ToList();

        }
        // Read por id
        public Produto ObterPorId(string id)
        {
            var filter = Builders<Produto>.Filter.Eq(p => p.Id, id);
            return _produtos.Find(filter).FirstOrDefault();
        }
        // Update
        public void Atualizar(string id, Produto produtoAtualizado)
        {
            var filter = Builders<Produto>.Filter.Eq(p => p.Id, id);
            var update = Builders<Produto>.Update
                .Set(p => p.Nome, produtoAtualizado.Nome)
                .Set(p => p.Preco, produtoAtualizado.Preco)
                .Set(p => p.Quantidade, produtoAtualizado.Quantidade);
            _produtos.UpdateOne(filter, update);
        }
        // Delete
        public void Deletar(string id)
        {
            var filter = Builders<Produto>.Filter.Eq(p => p.Id, id);
            _produtos.DeleteOne(filter);
        }
    }
}

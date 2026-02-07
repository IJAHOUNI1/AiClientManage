using AiClientManager.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;

namespace AiClientManager.Services
{
    public class ClientService
    {
        private readonly IMongoCollection<Client> _clients;

        public ClientService()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("ClientDB");
            _clients = database.GetCollection<Client>("Clients");
        }

        public List<Client> Get() => _clients.Find(c => true).ToList();

        public Client Create(Client client)
        {
            _clients.InsertOne(client);
            return client;
        }

        public Client? Update(string id, Client updatedClient)
        {
            var existingClient = _clients.Find(c => c.Id == id).FirstOrDefault();
            if (existingClient == null) return null;

            updatedClient.Id = id;
            _clients.ReplaceOne(c => c.Id == id, updatedClient);
            return updatedClient;
        }

        public bool Delete(string id)
        {
            var result = _clients.DeleteOne(c => c.Id == id);
            return result.DeletedCount > 0;
        }
    }
}

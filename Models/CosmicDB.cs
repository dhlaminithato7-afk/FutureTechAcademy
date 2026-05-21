using Microsoft.Azure.Cosmos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace FutureTechAcademy.Models
{
    public class CosmosDbService
    {
        private readonly CosmosClient client;
        private readonly Microsoft.Azure.Cosmos.Container container;

        public CosmosDbService()
        {
            var endpoint = ConfigurationManager.AppSettings["CosmosEndpoint"];
            var key = ConfigurationManager.AppSettings["CosmosKey"];
            var databaseName = ConfigurationManager.AppSettings["CosmosDatabase"];
            var containerName = ConfigurationManager.AppSettings["CosmosContainer"];

            client = new CosmosClient(endpoint, key);
            container = client.GetContainer(databaseName, containerName);
        }

        public async Task AddItemAsync(UserDetails details)
        {
            if (string.IsNullOrEmpty(details.Id))
            {
                details.Id = Guid.NewGuid().ToString();
            }
            if (string.IsNullOrEmpty(details.StudentsId))
            {
                details.StudentsId = Guid.NewGuid().ToString();
            }
            await container.CreateItemAsync(details, new PartitionKey(details.StudentsId));
        }

        public async Task<T> GetItemAsync<T>(string id, string partitionKey)
        {
            var response = await container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));
            return response.Resource;
        }

        public async Task<List<T>> GetDetailsAsync<T>(string userId)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.userid = @userid")
                .WithParameter("@userid", userId);

            var iterator = container.GetItemQueryIterator<T>(query);
            List<T> results = new List<T>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                results.AddRange(response.ToList());
            }
            return results;
        }
    }
}

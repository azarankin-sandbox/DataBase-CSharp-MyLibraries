using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using Microsoft.Azure.Cosmos;


namespace DataBaseHttpClientOOP_Libarary
{
    public class CosmosDB
    {

        public CosmosClient CosmosClient;
        public Database Database;
        public Container Container;

        //   public string DatabaseId;
        //  public string ContainerId;

        public CosmosDB() { }
        public CosmosDB(CosmosClient cosmosClient) => CosmosClient = cosmosClient;
        ~CosmosDB() => CosmosClient.Dispose(); //Dispose of CosmosClient


        public async Task SetDatabaseAsync(string databaseId)
        {
            // Create a new database
            this.Database = await this.CosmosClient.CreateDatabaseIfNotExistsAsync(databaseId);
            Console.WriteLine("Created Database: {0}\n", this.Database.Id);

        }

        public async Task SetContainerAsync(string containerId, string containerAddress, int maxRUs = 400)
        {
            // Create a new container
            this.Container = await this.Database.CreateContainerIfNotExistsAsync(containerId, containerAddress, maxRUs);
            Console.WriteLine("Created Container: {0}\n", this.Container.Id);
        }



        public QueryDefinition Query(string sqlQueryText) => new QueryDefinition(sqlQueryText);


        public async Task DeleteThisDatabaseAsync()
        {
            string databaseId = Database.Id;
            DatabaseResponse databaseResourceResponse = await this.Database.DeleteAsync(); // Also valid: await this.cosmosClient.Databases["FamilyDatabase"].DeleteAsync();
            Console.WriteLine("Deleted Database: {0}\n", databaseId);
            //CosmosClient.Dispose();// Delete the database and dispose of the Cosmos Client instance
        }


        public async Task DeleteDatabaseAsync(string databaseId)
        {
            Database database = CosmosClient.GetDatabase(databaseId);
            DatabaseResponse response = await database.DeleteAsync();
            Console.WriteLine("Deleted Database: {0}\n", databaseId);
            //CosmosClient.Dispose();// Delete the database and dispose of the Cosmos Client instance
        }


        public async Task ScaleContainerAsync()
        {
            // Read the current throughput
            int? throughput = await this.Container.ReadThroughputAsync();
            if (throughput.HasValue)
            {
                Console.WriteLine("Current provisioned throughput : {0}\n", throughput.Value);
                int newThroughput = throughput.Value + 100;
                // Update throughput
                await this.Container.ReplaceThroughputAsync(newThroughput);
                Console.WriteLine("New provisioned throughput : {0}\n", newThroughput);
            }
            // Scale the throughput provisioned on an existing Container.
            // You can scale the throughput (RU/s) of your container up and down to meet the needs of the workload. Learn more: https://aka.ms/cosmos-request-units
        }

    }
}

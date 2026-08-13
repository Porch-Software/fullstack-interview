using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ClientDashboardAPI.Models;
using ClientDashboardAPI.Data;
using System.Collections.Generic;

namespace ClientDashboardAPI.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly Data.IDataConnectionFactory _connectionFactory;

        public ClientRepository(Data.IDataConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Models.Client>> GetAllClientsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            var query = "SELECT * FROM Clients";
            using var command = new MySql.Data.MySqlClient.MySqlCommand(query, (MySql.Data.MySqlClient.MySqlConnection)connection);
            using var reader = await command.ExecuteReaderAsync();

            var clients = new List<Models.Client>();
            while (await reader.ReadAsync())
            {
                clients.Add(new Models.Client
                {
                    ClientID = reader.GetInt32("ClientID"),
                    FirstName = reader.GetString("FirstName"),
                    LastName = reader.GetString("LastName"),
                    MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString("MiddleName"),
                    ContactEmail = reader.GetString("ContactEmail"),
                    IsArchived = reader.GetBoolean("IsArchived")
                });
            }

            return clients;
        }

        public Task<Client> GetClientByIdAsync(int clientId)
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId)
        {
            throw new System.NotImplementedException();
        }
    }
}
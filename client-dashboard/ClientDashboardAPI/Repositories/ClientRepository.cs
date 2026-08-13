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

        public async Task<Client> GetClientByIdAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            Client client;
            var query = "SELECT * FROM Clients WHERE ClientID = @ClientID";
            using (var command = new MySql.Data.MySqlClient.MySqlCommand(query, (MySql.Data.MySqlClient.MySqlConnection)connection))
            {
                command.Parameters.AddWithValue("@ClientID", clientId);
                using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return null;
                }

                client = new Client
                {
                    ClientID = reader.GetInt32("ClientID"),
                    FirstName = reader.GetString("FirstName"),
                    LastName = reader.GetString("LastName"),
                    MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString("MiddleName"),
                    ContactEmail = reader.GetString("ContactEmail"),
                    IsArchived = reader.GetBoolean("IsArchived")
                };
            }

            client.PhoneNumbers = (await GetPhoneNumbersByClientIdAsync(clientId, connection)).ToList();
            return client;
        }

        public async Task<IEnumerable<PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            return await GetPhoneNumbersByClientIdAsync(clientId, connection);
        }

        private async Task<IEnumerable<PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId, IDbConnection connection)
        {
            var query = "SELECT * FROM PhoneNumbers WHERE ClientID = @ClientID";
            using var command = new MySql.Data.MySqlClient.MySqlCommand(query, (MySql.Data.MySqlClient.MySqlConnection)connection);
            command.Parameters.AddWithValue("@ClientID", clientId);
            using var reader = await command.ExecuteReaderAsync();

            var phoneNumbers = new List<PhoneNumbers>();
            while (await reader.ReadAsync())
            {
                phoneNumbers.Add(new PhoneNumbers
                {
                    PhoneNumberID = reader.GetInt32("PhoneNumberID"),
                    ClientID = reader.GetInt32("ClientID"),
                    PhoneNumber = reader.GetString("PhoneNumber"),
                    PhoneType = reader.IsDBNull(reader.GetOrdinal("PhoneType")) ? null : reader.GetString("PhoneType")
                });
            }

            return phoneNumbers;
        }

        public async Task<int> CreateClientAsync(Client client)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            int newClientId;
            var insertClientQuery = @"INSERT INTO Clients (FirstName, LastName, MiddleName, ContactEmail)
                                       VALUES (@FirstName, @LastName, @MiddleName, @ContactEmail);
                                       SELECT LAST_INSERT_ID();";
            using (var command = new MySql.Data.MySqlClient.MySqlCommand(insertClientQuery, (MySql.Data.MySqlClient.MySqlConnection)connection))
            {
                command.Parameters.AddWithValue("@FirstName", client.FirstName);
                command.Parameters.AddWithValue("@LastName", client.LastName);
                command.Parameters.AddWithValue("@MiddleName", (object)client.MiddleName ?? System.DBNull.Value);
                command.Parameters.AddWithValue("@ContactEmail", client.ContactEmail);
                newClientId = System.Convert.ToInt32(await command.ExecuteScalarAsync());
            }

            foreach (var phoneNumber in client.PhoneNumbers ?? new List<PhoneNumbers>())
            {
                var insertPhoneQuery = @"INSERT INTO PhoneNumbers (ClientID, PhoneNumber, PhoneType)
                                          VALUES (@ClientID, @PhoneNumber, @PhoneType)";
                using var command = new MySql.Data.MySqlClient.MySqlCommand(insertPhoneQuery, (MySql.Data.MySqlClient.MySqlConnection)connection);
                command.Parameters.AddWithValue("@ClientID", newClientId);
                command.Parameters.AddWithValue("@PhoneNumber", phoneNumber.PhoneNumber);
                command.Parameters.AddWithValue("@PhoneType", (object)phoneNumber.PhoneType ?? System.DBNull.Value);
                await command.ExecuteNonQueryAsync();
            }

            return newClientId;
        }

        public async Task UpdateClientAsync(Client client)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            var updateClientQuery = @"UPDATE Clients
                                       SET FirstName = @FirstName, LastName = @LastName,
                                           MiddleName = @MiddleName, ContactEmail = @ContactEmail
                                       WHERE ClientID = @ClientID";
            using (var command = new MySql.Data.MySqlClient.MySqlCommand(updateClientQuery, (MySql.Data.MySqlClient.MySqlConnection)connection))
            {
                command.Parameters.AddWithValue("@ClientID", client.ClientID);
                command.Parameters.AddWithValue("@FirstName", client.FirstName);
                command.Parameters.AddWithValue("@LastName", client.LastName);
                command.Parameters.AddWithValue("@MiddleName", (object)client.MiddleName ?? System.DBNull.Value);
                command.Parameters.AddWithValue("@ContactEmail", client.ContactEmail);
                await command.ExecuteNonQueryAsync();
            }

            var deletePhonesQuery = "DELETE FROM PhoneNumbers WHERE ClientID = @ClientID";
            using (var command = new MySql.Data.MySqlClient.MySqlCommand(deletePhonesQuery, (MySql.Data.MySqlClient.MySqlConnection)connection))
            {
                command.Parameters.AddWithValue("@ClientID", client.ClientID);
                await command.ExecuteNonQueryAsync();
            }

            foreach (var phoneNumber in client.PhoneNumbers ?? new List<PhoneNumbers>())
            {
                var insertPhoneQuery = @"INSERT INTO PhoneNumbers (ClientID, PhoneNumber, PhoneType)
                                          VALUES (@ClientID, @PhoneNumber, @PhoneType)";
                using var command = new MySql.Data.MySqlClient.MySqlCommand(insertPhoneQuery, (MySql.Data.MySqlClient.MySqlConnection)connection);
                command.Parameters.AddWithValue("@ClientID", client.ClientID);
                command.Parameters.AddWithValue("@PhoneNumber", phoneNumber.PhoneNumber);
                command.Parameters.AddWithValue("@PhoneType", (object)phoneNumber.PhoneType ?? System.DBNull.Value);
                await command.ExecuteNonQueryAsync();
            }
        }

        public async Task ArchiveClientAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            var query = "UPDATE Clients SET IsArchived = 1 WHERE ClientID = @ClientID";
            using var command = new MySql.Data.MySqlClient.MySqlCommand(query, (MySql.Data.MySqlClient.MySqlConnection)connection);
            command.Parameters.AddWithValue("@ClientID", clientId);
            await command.ExecuteNonQueryAsync();
        }
    }
}
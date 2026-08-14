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

            var query = "SELECT * FROM Clients";
            return await connection.QueryAsync<Client>(query);
        }

        public async Task<Client> GetClientByIdAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = "SELECT * FROM Clients WHERE ClientID = @ClientID";
            var client = await connection.QuerySingleOrDefaultAsync<Client>(query, new { ClientID = clientId });

            if (client == null)
            {
                return null;
            }

            client.PhoneNumbers = (await GetPhoneNumbersByClientIdAsync(clientId, connection)).ToList();
            return client;
        }

        public async Task<IEnumerable<PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await GetPhoneNumbersByClientIdAsync(clientId, connection);
        }

        private async Task<IEnumerable<PhoneNumbers>> GetPhoneNumbersByClientIdAsync(int clientId, IDbConnection connection)
        {
            var query = "SELECT * FROM PhoneNumbers WHERE ClientID = @ClientID";
            return await connection.QueryAsync<PhoneNumbers>(query, new { ClientID = clientId });
        }

        public async Task<int> CreateClientAsync(Client client)
        {
            using var connection = _connectionFactory.CreateConnection();

            var insertClientQuery = @"INSERT INTO Clients (FirstName, LastName, MiddleName, ContactEmail, ImageOption)
                                       VALUES (@FirstName, @LastName, @MiddleName, @ContactEmail, @ImageOption);
                                       SELECT LAST_INSERT_ID();";
            var newClientId = await connection.ExecuteScalarAsync<int>(insertClientQuery, client);

            foreach (var phoneNumber in client.PhoneNumbers ?? new List<PhoneNumbers>())
            {
                var insertPhoneQuery = @"INSERT INTO PhoneNumbers (ClientID, PhoneNumber, PhoneType)
                                          VALUES (@ClientID, @PhoneNumber, @PhoneType)";
                await connection.ExecuteAsync(insertPhoneQuery, new { ClientID = newClientId, phoneNumber.PhoneNumber, phoneNumber.PhoneType });
            }

            return newClientId;
        }

        public async Task UpdateClientAsync(Client client)
        {
            using var connection = _connectionFactory.CreateConnection();

            var updateClientQuery = @"UPDATE Clients
                                       SET FirstName = @FirstName, LastName = @LastName,
                                           MiddleName = @MiddleName, ContactEmail = @ContactEmail,
                                           ImageOption = @ImageOption
                                       WHERE ClientID = @ClientID";
            await connection.ExecuteAsync(updateClientQuery, client);

            var deletePhonesQuery = "DELETE FROM PhoneNumbers WHERE ClientID = @ClientID";
            await connection.ExecuteAsync(deletePhonesQuery, new { client.ClientID });

            foreach (var phoneNumber in client.PhoneNumbers ?? new List<PhoneNumbers>())
            {
                var insertPhoneQuery = @"INSERT INTO PhoneNumbers (ClientID, PhoneNumber, PhoneType)
                                          VALUES (@ClientID, @PhoneNumber, @PhoneType)";
                await connection.ExecuteAsync(insertPhoneQuery, new { ClientID = client.ClientID, phoneNumber.PhoneNumber, phoneNumber.PhoneType });
            }
        }

        public async Task ArchiveClientAsync(int clientId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var query = "UPDATE Clients SET IsArchived = 1 WHERE ClientID = @ClientID";
            await connection.ExecuteAsync(query, new { ClientID = clientId });
        }
    }
}

using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ClientDashboardAPI.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace ClientDashboardAPI.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly string _connectionString;

        public ClientRepository(IConfiguration configuration)
        {
            var host = configuration["DBHOST"] ?? "localhost";
            var db = configuration["ConnectionStrings:MYSQL_DATABASE"] ?? "ClientDashboardDB";
            var user = configuration["ConnectionStrings:MYSQL_USER"] ?? "newuser";
            var pass = configuration["ConnectionStrings:MYSQL_PASSWORD"] ?? "password";

            _connectionString = $"Server={host};Database={db};Uid={user};Pwd={pass};";
        }

        private IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync()
        {
            var sql = @"
                SELECT c.*, p.* 
                FROM Clients c 
                LEFT JOIN PhoneNumbers p ON c.Id = p.ClientId 
                WHERE c.IsArchived = 0
                ORDER BY c.Id DESC;";

            using var connection = CreateConnection();
            var clientDict = new Dictionary<int, Client>();

            var clients = await connection.QueryAsync<Client, PhoneNumber, Client>(
                sql,
                (client, phone) =>
                {
                    if (!clientDict.TryGetValue(client.Id, out var currentClient))
                    {
                        currentClient = client;
                        clientDict.Add(currentClient.Id, currentClient);
                    }

                    if (phone != null)
                    {
                        currentClient.PhoneNumbers.Add(phone);
                    }
                    return currentClient;
                },
                splitOn: "Id"
            );

            return clientDict.Values;
        }

        public async Task<Client> GetClientByIdAsync(int id)
        {
            var sql = @"
                SELECT c.*, p.* 
                FROM Clients c 
                LEFT JOIN PhoneNumbers p ON c.Id = p.ClientId 
                WHERE c.Id = @Id AND c.IsArchived = 0;";

            using var connection = CreateConnection();
            Client result = null;

            await connection.QueryAsync<Client, PhoneNumber, Client>(
                sql,
                (client, phone) =>
                {
                    if (result == null)
                    {
                        result = client;
                    }

                    if (phone != null)
                    {
                        result.PhoneNumbers.Add(phone);
                    }
                    return result;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return result;
        }

        public async Task<int> CreateClientAsync(Client client)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            var insertClientSql = @"
                INSERT INTO Clients (FirstName, LastName, Email, IsArchived) 
                VALUES (@FirstName, @LastName, @Email, 0);
                SELECT LAST_INSERT_ID();";

            var clientId = await connection.ExecuteScalarAsync<int>(insertClientSql, client, transaction);

            if (client.PhoneNumbers != null && client.PhoneNumbers.Any())
            {
                var insertPhoneSql = "INSERT INTO PhoneNumbers (ClientId, Number) VALUES (@ClientId, @Number);";
                foreach (var phone in client.PhoneNumbers)
                {
                    phone.ClientId = clientId;
                    await connection.ExecuteAsync(insertPhoneSql, phone, transaction);
                }
            }

            transaction.Commit();
            return clientId;
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            using var connection = CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            var updateClientSql = @"
                UPDATE Clients 
                SET FirstName = @FirstName, LastName = @LastName, Email = @Email 
                WHERE Id = @Id;";

            var affected = await connection.ExecuteAsync(updateClientSql, client, transaction);
            if (affected == 0) return false;

            // Simple approach: delete existing numbers and insert new ones
            var deletePhonesSql = "DELETE FROM PhoneNumbers WHERE ClientId = @ClientId;";
            await connection.ExecuteAsync(deletePhonesSql, new { ClientId = client.Id }, transaction);

            if (client.PhoneNumbers != null && client.PhoneNumbers.Any())
            {
                var insertPhoneSql = "INSERT INTO PhoneNumbers (ClientId, Number) VALUES (@ClientId, @Number);";
                foreach (var phone in client.PhoneNumbers)
                {
                    phone.ClientId = client.Id;
                    await connection.ExecuteAsync(insertPhoneSql, phone, transaction);
                }
            }

            transaction.Commit();
            return true;
        }

        public async Task<bool> ArchiveClientAsync(int id)
        {
            var sql = "UPDATE Clients SET IsArchived = 1 WHERE Id = @Id;";
            using var connection = CreateConnection();
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}

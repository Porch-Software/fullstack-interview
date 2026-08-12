using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

using ClientDashboardAPI.Dtos;
using ClientDashboardAPI.Models;

namespace ClientDashboardAPI.Data
{
    public class ClientRepository
    {
        private readonly string _connectionString;

        public ClientRepository(IConfiguration configuration)
        {
            var host = configuration["DBHOST"] ?? "localhost";
            var user = configuration.GetConnectionString("MYSQL_USER");
            var password = configuration.GetConnectionString("MYSQL_PASSWORD");
            var database = configuration.GetConnectionString("MYSQL_DATABASE");

            _connectionString = $"Server={host};Port=3306;Database={database};Uid={user};Pwd={password};";
        }

        private IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<Client> GetByIdAsync(int id)
        {
            using (var conn = CreateConnection())
            {
                const string sql = @"
                    SELECT Id, FirstName, LastName, Email, CreatedAt, UpdatedAt, IsArchived, ArchivedAt
                    FROM Clients
                    WHERE Id = @Id";

                var client = await conn.QuerySingleOrDefaultAsync<Client>(sql, new { Id = id });
                return await AttachPhonesAsync(conn, client);
            }
        }

        public async Task<IEnumerable<Client>> GetAllAsync(bool includeArchived = false)
        {
            using (var conn = CreateConnection())
            {
                var sql = @"
                    SELECT Id, FirstName, LastName, Email, CreatedAt, UpdatedAt, IsArchived, ArchivedAt
                    FROM Clients";
                sql += (!includeArchived ? " WHERE IsArchived = 0" : "") + " ORDER BY LastName, FirstName";

                var clients = (await conn.QueryAsync<Client>(sql)).ToList();
                if (clients.Count == 0)
                {
                    return clients;
                }

                // One phone query for all clients (avoids N+1).
                var phones = (await conn.QueryAsync<PhoneNumber>(@"
                    SELECT Id, ClientId, PhoneNumber AS Number, CreatedAt, UpdatedAt
                    FROM PhoneNumbers
                    WHERE ClientId IN @ClientIds",
                    new { ClientIds = clients.Select(c => c.Id).ToList() })).ToList();

                var phonesByClientId = phones
                    .GroupBy(p => p.ClientId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                foreach (var client in clients)
                {
                    client.PhoneNumbers = phonesByClientId.TryGetValue(client.Id, out var list)
                        ? list
                        : new List<PhoneNumber>();
                }

                return clients;
            }
        }

        public async Task<Client> CreateAsync(CreateClientRequest request)
        {
            int id;

            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    const string insertClientSql = @"
                        INSERT INTO Clients (FirstName, LastName, Email)
                        VALUES (@FirstName, @LastName, @Email);
                        SELECT LAST_INSERT_ID();";

                    id = await conn.ExecuteScalarAsync<int>(insertClientSql, request, tx);
                    await ReplacePhonesAsync(conn, tx, id, request.PhoneNumbers);
                    tx.Commit();
                }
            }

            return await GetByIdAsync(id);
        }

        public async Task<Client> UpdateAsync(int id, UpdateClientRequest request)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    const string updateSql = @"
                        UPDATE Clients
                        SET FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email
                        WHERE Id = @Id";

                    var rows = await conn.ExecuteAsync(updateSql, new
                    {
                        Id = id,
                        request.FirstName,
                        request.LastName,
                        request.Email
                    }, tx);

                    if (rows == 0)
                    {
                        return null;
                    }

                    await ReplacePhonesAsync(conn, tx, id, request.PhoneNumbers);
                    tx.Commit();
                }
            }

            return await GetByIdAsync(id);
        }

        public async Task<bool> ArchiveAsync(int id)
        {
            using (var conn = CreateConnection())
            {
                const string sql = @"
                    UPDATE Clients
                    SET IsArchived = 1,
                        ArchivedAt = UTC_TIMESTAMP()
                    WHERE Id = @Id
                      AND IsArchived = 0";

                var rows = await conn.ExecuteAsync(sql, new { Id = id });
                return rows > 0;
            }
        }

        private async Task<IEnumerable<PhoneNumber>> GetPhonesForClientAsync(IDbConnection conn, int clientId)
        {
            const string sql = @"
                SELECT Id, ClientId, PhoneNumber AS Number, CreatedAt, UpdatedAt
                FROM PhoneNumbers
                WHERE ClientId = @ClientId";

            return await conn.QueryAsync<PhoneNumber>(sql, new { ClientId = clientId });
        }

        // Full replace keeps update simple: delete existing rows, then insert the new list.
        private async Task ReplacePhonesAsync(
            IDbConnection conn,
            IDbTransaction tx,
            int clientId,
            IEnumerable<string> phones)
        {
            await conn.ExecuteAsync(
                "DELETE FROM PhoneNumbers WHERE ClientId = @ClientId",
                new { ClientId = clientId },
                tx);

            if (phones == null)
            {
                return;
            }

            const string insertSql = @"
                INSERT INTO PhoneNumbers (ClientId, PhoneNumber)
                VALUES (@ClientId, @PhoneNumber)";

            foreach (var phone in phones.Where(p => !string.IsNullOrWhiteSpace(p)))
            {
                await conn.ExecuteAsync(
                    insertSql,
                    new { ClientId = clientId, PhoneNumber = phone.Trim() },
                    tx);
            }
        }

        private async Task<Client> AttachPhonesAsync(IDbConnection conn, Client client)
        {
            if (client == null)
            {
                return null;
            }

            client.PhoneNumbers = (await GetPhonesForClientAsync(conn, client.Id)).ToList();
            return client;
        }
    }
}

using System;
using System.Data;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace ClientDashboardAPI.Data
{
    public interface IDataConnectionFactory
    {
        IDbConnection CreateConnection();
    }

    public class DataConnectionFactory : IDataConnectionFactory
    {
        private string _connectionString;

        public DataConnectionFactory(IConfiguration configuration)
        {
            var host = Environment.GetEnvironmentVariable("DBHOST") ?? "localhost";
            var user = configuration["ConnectionStrings:MYSQL_USER"];
            var password = configuration["ConnectionStrings:MYSQL_PASSWORD"];
            var database = configuration["ConnectionStrings:MYSQL_DATABASE"];

            _connectionString = $"Server={host};Database={database};Uid={user};Pwd={password};";

        }

        public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
    }
}
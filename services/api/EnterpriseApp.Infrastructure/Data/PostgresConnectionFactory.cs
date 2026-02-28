using EnterpriseApp.Core.Interfaces;
using System.Data;
using Npgsql;


namespace EnterpriseApp.Infrastructure.Data
{
    public class PostgresConnectionFactory : IConnectionFactory
    {
        private readonly string _postgresConnectionString;

        public PostgresConnectionFactory(string postgresConnectionString)
        {
            _postgresConnectionString = postgresConnectionString;
        }

        public IDbConnection CreateConnection()
        {
            var connection = new NpgsqlConnection(_postgresConnectionString);
            connection.Open();
            return connection;
        }
    }
}

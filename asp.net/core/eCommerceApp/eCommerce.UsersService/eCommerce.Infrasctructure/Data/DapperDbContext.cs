using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.Data
{
    public class PostgresConnection
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;
        public PostgresConnection(IConfiguration configuration)
        {
            _configuration = configuration;
            string connectionTemplate = _configuration.GetConnectionString("PostgresConnection")!;
            string connectionString = connectionTemplate
                .Replace("$POSTGRES_HOST", Environment.GetEnvironmentVariable("POSTGRES_HOST"))
                .Replace("$POSTGRES_PORT", Environment.GetEnvironmentVariable("POSTGRES_PORT"))
                .Replace("$POSTGRES_DATABASE", Environment.GetEnvironmentVariable("POSTGRES_DATABASE"))
                .Replace("$POSTGRES_USERNAME", Environment.GetEnvironmentVariable("POSTGRES_USERNAME"))
                .Replace("$POSTGRES_PASSWORD", Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"));
            _connection = new NpgsqlConnection(connectionString);   
        }

        public IDbConnection DbConnection => _connection;
    }
}

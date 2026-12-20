using Microsoft.Data.Sqlite;
using System.Data;

namespace DentaLuxApp.Services
{
    public class DentalDbService
    {
        private readonly string _connectionString;
        public DentalDbService(string connectionString) => _connectionString = connectionString;

        public IDbConnection CreateConnection() => new SqliteConnection(_connectionString);
    }
}
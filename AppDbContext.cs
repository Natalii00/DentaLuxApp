using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DentaLuxApp
{
    internal class AppDbContext
    {
        public class DentalRepository
        {
            private readonly string _connectionString;
            public DentalRepository(string connectionString) => _connectionString = connectionString;

            public IDbConnection CreateConnection() => new SqliteConnection(_connectionString);
        }
    }
}

using DentaLuxApp.Services;
using Microsoft.Data.Sqlite;
using System.Data;

namespace DentaLuxApp.Services
{
    public class AuditService
    {
        private readonly DentalDbService _db;
        public AuditService(DentalDbService db) => _db = db;

        public void LogView(int userId, int cardId)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO AuditView(user_id, card_id, action) VALUES (@u, @c, 'VIEW')", (SqliteConnection)conn);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@c", cardId);
            cmd.ExecuteNonQuery();
        }
    }
}
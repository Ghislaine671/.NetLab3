using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class AuthController
    {
        public bool Login(string email, string password)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT u.UserID, u.FullName, u.Email, u.Role, l.LecturerID
                           FROM Users u
                           LEFT JOIN Lecturers l ON l.UserID = u.UserID
                           WHERE u.Email = @email
                             AND u.PasswordHash = SHA2(@password, 256)
                             AND u.IsActive = 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return false;

            Session.UserID = reader.GetInt32("UserID");
            Session.FullName = reader.GetString("FullName");
            Session.Email = reader.GetString("Email");
            Session.Role = reader.GetString("Role");
            Session.LecturerID = reader.IsDBNull(reader.GetOrdinal("LecturerID"))
                ? null : reader.GetInt32("LecturerID");
            return true;
        }

        public void Logout() => Session.Clear();
    }
}

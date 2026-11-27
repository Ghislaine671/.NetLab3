using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class UserController
    {
        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT * FROM Users ORDER BY FullName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public bool EmailExists(string email, int excludeUserID = 0)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email=@e AND UserID<>@id", conn);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@id", excludeUserID);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void AddUser(User u, string plainPassword)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                @"INSERT INTO Users (FullName,Email,PasswordHash,Role,IsActive)
                  VALUES (@n,@e,SHA2(@p,256),@r,@a)", conn);
            cmd.Parameters.AddWithValue("@n", u.FullName);
            cmd.Parameters.AddWithValue("@e", u.Email);
            cmd.Parameters.AddWithValue("@p", plainPassword);
            cmd.Parameters.AddWithValue("@r", u.Role);
            cmd.Parameters.AddWithValue("@a", u.IsActive ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(User u)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Users SET FullName=@n,Email=@e,Role=@r,IsActive=@a WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@n", u.FullName);
            cmd.Parameters.AddWithValue("@e", u.Email);
            cmd.Parameters.AddWithValue("@r", u.Role);
            cmd.Parameters.AddWithValue("@a", u.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", u.UserID);
            cmd.ExecuteNonQuery();
        }

        public void ResetPassword(int userID, string newPassword)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Users SET PasswordHash=SHA2(@p,256) WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.Parameters.AddWithValue("@id", userID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int userID)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM Users WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@id", userID);
            cmd.ExecuteNonQuery();
        }

        private User Map(MySqlDataReader r) => new()
        {
            UserID = r.GetInt32("UserID"),
            FullName = r.GetString("FullName"),
            Email = r.GetString("Email"),
            Role = r.GetString("Role"),
            IsActive = r.GetBoolean("IsActive"),
            CreatedAt = r.GetDateTime("CreatedAt")
        };
    }
}

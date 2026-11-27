using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class NotificationController
    {
        public List<Notification> GetForUser(int userID)
        {
            var list = new List<Notification>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM Notifications WHERE UserID=@id ORDER BY CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@id", userID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Notification
                {
                    NotificationID = r.GetInt32("NotificationID"),
                    UserID = r.GetInt32("UserID"),
                    Message = r.GetString("Message"),
                    IsRead = r.GetBoolean("IsRead"),
                    CreatedAt = r.GetDateTime("CreatedAt")
                });
            return list;
        }

        public int GetUnreadCount(int userID)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM Notifications WHERE UserID=@id AND IsRead=0", conn);
            cmd.Parameters.AddWithValue("@id", userID);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Send(int userID, string message)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO Notifications (UserID,Message) VALUES (@u,@m)", conn);
            cmd.Parameters.AddWithValue("@u", userID);
            cmd.Parameters.AddWithValue("@m", message);
            cmd.ExecuteNonQuery();
        }

        public void MarkAllRead(int userID)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Notifications SET IsRead=1 WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@id", userID);
            cmd.ExecuteNonQuery();
        }
    }
}

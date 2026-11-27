using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class LecturerController
    {
        public List<Lecturer> GetAll()
        {
            var list = new List<Lecturer>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT l.*, d.DepartmentName FROM Lecturers l
                           JOIN Departments d ON d.DepartmentID = l.DepartmentID
                           ORDER BY l.FullName";
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public List<Lecturer> GetByDepartment(int deptID)
        {
            var list = new List<Lecturer>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT l.*, d.DepartmentName FROM Lecturers l
                           JOIN Departments d ON d.DepartmentID = l.DepartmentID
                           WHERE l.DepartmentID = @id ORDER BY l.FullName";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", deptID);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public Lecturer? GetByUserID(int userID)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT l.*, d.DepartmentName FROM Lecturers l
                           JOIN Departments d ON d.DepartmentID = l.DepartmentID
                           WHERE l.UserID = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userID);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public void Add(Lecturer l)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                @"INSERT INTO Lecturers (UserID,DepartmentID,FullName,Email,Qualification,Specialization,MaxWorkloadHours)
                  VALUES (@u,@d,@n,@e,@q,@s,@m)", conn);
            cmd.Parameters.AddWithValue("@u", l.UserID);
            cmd.Parameters.AddWithValue("@d", l.DepartmentID);
            cmd.Parameters.AddWithValue("@n", l.FullName);
            cmd.Parameters.AddWithValue("@e", l.Email);
            cmd.Parameters.AddWithValue("@q", l.Qualification);
            cmd.Parameters.AddWithValue("@s", l.Specialization);
            cmd.Parameters.AddWithValue("@m", l.MaxWorkloadHours);
            cmd.ExecuteNonQuery();
        }

        public void Update(Lecturer l)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                @"UPDATE Lecturers SET DepartmentID=@d,FullName=@n,Email=@e,
                  Qualification=@q,Specialization=@s,MaxWorkloadHours=@m
                  WHERE LecturerID=@id", conn);
            cmd.Parameters.AddWithValue("@d", l.DepartmentID);
            cmd.Parameters.AddWithValue("@n", l.FullName);
            cmd.Parameters.AddWithValue("@e", l.Email);
            cmd.Parameters.AddWithValue("@q", l.Qualification);
            cmd.Parameters.AddWithValue("@s", l.Specialization);
            cmd.Parameters.AddWithValue("@m", l.MaxWorkloadHours);
            cmd.Parameters.AddWithValue("@id", l.LecturerID);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM Lecturers WHERE LecturerID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private Lecturer Map(MySqlDataReader r) => new()
        {
            LecturerID = r.GetInt32("LecturerID"),
            UserID = r.GetInt32("UserID"),
            DepartmentID = r.GetInt32("DepartmentID"),
            DepartmentName = r.GetString("DepartmentName"),
            FullName = r.GetString("FullName"),
            Email = r.GetString("Email"),
            Qualification = r.IsDBNull(r.GetOrdinal("Qualification")) ? "" : r.GetString("Qualification"),
            Specialization = r.IsDBNull(r.GetOrdinal("Specialization")) ? "" : r.GetString("Specialization"),
            MaxWorkloadHours = r.GetInt32("MaxWorkloadHours")
        };
    }
}

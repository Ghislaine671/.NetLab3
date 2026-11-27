using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class DepartmentController
    {
        public List<Department> GetAll()
        {
            var list = new List<Department>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT * FROM Departments ORDER BY DepartmentName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Department
                {
                    DepartmentID = r.GetInt32("DepartmentID"),
                    DepartmentName = r.GetString("DepartmentName"),
                    DepartmentCode = r.GetString("DepartmentCode")
                });
            return list;
        }

        public void Add(Department d)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO Departments (DepartmentName,DepartmentCode) VALUES (@n,@c)", conn);
            cmd.Parameters.AddWithValue("@n", d.DepartmentName);
            cmd.Parameters.AddWithValue("@c", d.DepartmentCode);
            cmd.ExecuteNonQuery();
        }

        public void Update(Department d)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Departments SET DepartmentName=@n,DepartmentCode=@c WHERE DepartmentID=@id", conn);
            cmd.Parameters.AddWithValue("@n", d.DepartmentName);
            cmd.Parameters.AddWithValue("@c", d.DepartmentCode);
            cmd.Parameters.AddWithValue("@id", d.DepartmentID);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM Departments WHERE DepartmentID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public class CourseController
    {
        public List<Course> GetAll()
        {
            var list = new List<Course>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT c.*, d.DepartmentName FROM Courses c
                           JOIN Departments d ON d.DepartmentID = c.DepartmentID
                           ORDER BY c.CourseCode";
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Course
                {
                    CourseID = r.GetInt32("CourseID"),
                    DepartmentID = r.GetInt32("DepartmentID"),
                    DepartmentName = r.GetString("DepartmentName"),
                    CourseName = r.GetString("CourseName"),
                    CourseCode = r.GetString("CourseCode"),
                    CreditHours = r.GetInt32("CreditHours")
                });
            return list;
        }

        public List<Course> GetByDepartment(int deptID)
        {
            var list = new List<Course>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT c.*, d.DepartmentName FROM Courses c JOIN Departments d ON d.DepartmentID=c.DepartmentID WHERE c.DepartmentID=@id ORDER BY c.CourseCode", conn);
            cmd.Parameters.AddWithValue("@id", deptID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Course
                {
                    CourseID = r.GetInt32("CourseID"),
                    DepartmentID = r.GetInt32("DepartmentID"),
                    DepartmentName = r.GetString("DepartmentName"),
                    CourseName = r.GetString("CourseName"),
                    CourseCode = r.GetString("CourseCode"),
                    CreditHours = r.GetInt32("CreditHours")
                });
            return list;
        }

        public void Add(Course c)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO Courses (DepartmentID,CourseName,CourseCode,CreditHours) VALUES (@d,@n,@c,@h)", conn);
            cmd.Parameters.AddWithValue("@d", c.DepartmentID);
            cmd.Parameters.AddWithValue("@n", c.CourseName);
            cmd.Parameters.AddWithValue("@c", c.CourseCode);
            cmd.Parameters.AddWithValue("@h", c.CreditHours);
            cmd.ExecuteNonQuery();
        }

        public void Update(Course c)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Courses SET DepartmentID=@d,CourseName=@n,CourseCode=@c,CreditHours=@h WHERE CourseID=@id", conn);
            cmd.Parameters.AddWithValue("@d", c.DepartmentID);
            cmd.Parameters.AddWithValue("@n", c.CourseName);
            cmd.Parameters.AddWithValue("@c", c.CourseCode);
            cmd.Parameters.AddWithValue("@h", c.CreditHours);
            cmd.Parameters.AddWithValue("@id", c.CourseID);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM Courses WHERE CourseID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}

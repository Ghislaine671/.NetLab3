using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class WorkloadController
    {
        public List<AcademicTerm> GetAllTerms()
        {
            var list = new List<AcademicTerm>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT * FROM AcademicTerms ORDER BY AcademicYear DESC, TermName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new AcademicTerm
                {
                    TermID = r.GetInt32("TermID"),
                    TermName = r.GetString("TermName"),
                    AcademicYear = r.GetString("AcademicYear"),
                    StartDate = r.IsDBNull(r.GetOrdinal("StartDate")) ? null : r.GetDateTime("StartDate"),
                    EndDate = r.IsDBNull(r.GetOrdinal("EndDate")) ? null : r.GetDateTime("EndDate")
                });
            return list;
        }

        public void AddTerm(AcademicTerm t)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO AcademicTerms (TermName,AcademicYear,StartDate,EndDate) VALUES (@n,@y,@s,@e)", conn);
            cmd.Parameters.AddWithValue("@n", t.TermName);
            cmd.Parameters.AddWithValue("@y", t.AcademicYear);
            cmd.Parameters.AddWithValue("@s", (object?)t.StartDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@e", (object?)t.EndDate ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public List<WorkloadAssignment> GetAssignments(int? lecturerID = null, int? termID = null)
        {
            var list = new List<WorkloadAssignment>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT wa.*, l.FullName AS LecturerName,
                                  c.CourseName, c.CourseCode,
                                  t.TermName
                           FROM WorkloadAssignments wa
                           JOIN Lecturers l ON l.LecturerID = wa.LecturerID
                           JOIN Courses c ON c.CourseID = wa.CourseID
                           JOIN AcademicTerms t ON t.TermID = wa.TermID
                           WHERE (@lid IS NULL OR wa.LecturerID = @lid)
                             AND (@tid IS NULL OR wa.TermID = @tid)
                           ORDER BY l.FullName, c.CourseCode";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@lid", (object?)lecturerID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tid", (object?)termID ?? DBNull.Value);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new WorkloadAssignment
                {
                    AssignmentID = r.GetInt32("AssignmentID"),
                    LecturerID = r.GetInt32("LecturerID"),
                    LecturerName = r.GetString("LecturerName"),
                    CourseID = r.GetInt32("CourseID"),
                    CourseName = r.GetString("CourseName"),
                    CourseCode = r.GetString("CourseCode"),
                    TermID = r.GetInt32("TermID"),
                    TermName = r.GetString("TermName"),
                    HoursPerWeek = r.GetDecimal("HoursPerWeek"),
                    AssignedDate = r.GetDateTime("AssignedDate")
                });
            return list;
        }

        public decimal GetTotalWorkload(int lecturerID, int termID)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(HoursPerWeek),0) FROM WorkloadAssignments WHERE LecturerID=@l AND TermID=@t", conn);
            cmd.Parameters.AddWithValue("@l", lecturerID);
            cmd.Parameters.AddWithValue("@t", termID);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        public void AssignWorkload(WorkloadAssignment wa)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO WorkloadAssignments (LecturerID,CourseID,TermID,HoursPerWeek) VALUES (@l,@c,@t,@h)", conn);
            cmd.Parameters.AddWithValue("@l", wa.LecturerID);
            cmd.Parameters.AddWithValue("@c", wa.CourseID);
            cmd.Parameters.AddWithValue("@t", wa.TermID);
            cmd.Parameters.AddWithValue("@h", wa.HoursPerWeek);
            cmd.ExecuteNonQuery();
        }

        public void DeleteAssignment(int id)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM WorkloadAssignments WHERE AssignmentID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Returns lecturers with their total workload for a term
        public List<(Lecturer Lecturer, decimal TotalHours)> GetWorkloadSummary(int termID)
        {
            var result = new List<(Lecturer, decimal)>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT l.*, d.DepartmentName,
                                  COALESCE(SUM(wa.HoursPerWeek),0) AS TotalHours
                           FROM Lecturers l
                           JOIN Departments d ON d.DepartmentID = l.DepartmentID
                           LEFT JOIN WorkloadAssignments wa ON wa.LecturerID = l.LecturerID AND wa.TermID = @t
                           GROUP BY l.LecturerID
                           ORDER BY l.FullName";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@t", termID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var lec = new Lecturer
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
                result.Add((lec, r.GetDecimal("TotalHours")));
            }
            return result;
        }
    }
}

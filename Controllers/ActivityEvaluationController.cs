using MySql.Data.MySqlClient;
using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Models;

namespace AcademicWorkloadSystem.Controllers
{
    public class ActivityController
    {
        public List<LecturerActivity> GetActivities(int? lecturerID = null, int? termID = null)
        {
            var list = new List<LecturerActivity>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT la.*, l.FullName AS LecturerName, t.TermName
                           FROM LecturerActivities la
                           JOIN Lecturers l ON l.LecturerID = la.LecturerID
                           JOIN AcademicTerms t ON t.TermID = la.TermID
                           WHERE (@lid IS NULL OR la.LecturerID = @lid)
                             AND (@tid IS NULL OR la.TermID = @tid)
                           ORDER BY la.ActivityDate DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@lid", (object?)lecturerID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tid", (object?)termID ?? DBNull.Value);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LecturerActivity
                {
                    ActivityID = r.GetInt32("ActivityID"),
                    LecturerID = r.GetInt32("LecturerID"),
                    LecturerName = r.GetString("LecturerName"),
                    TermID = r.GetInt32("TermID"),
                    TermName = r.GetString("TermName"),
                    ActivityType = r.GetString("ActivityType"),
                    Description = r.IsDBNull(r.GetOrdinal("Description")) ? "" : r.GetString("Description"),
                    HoursSpent = r.GetDecimal("HoursSpent"),
                    ActivityDate = r.GetDateTime("ActivityDate")
                });
            return list;
        }

        public void Add(LecturerActivity a)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                @"INSERT INTO LecturerActivities (LecturerID,TermID,ActivityType,Description,HoursSpent,ActivityDate)
                  VALUES (@l,@t,@at,@d,@h,@ad)", conn);
            cmd.Parameters.AddWithValue("@l", a.LecturerID);
            cmd.Parameters.AddWithValue("@t", a.TermID);
            cmd.Parameters.AddWithValue("@at", a.ActivityType);
            cmd.Parameters.AddWithValue("@d", a.Description);
            cmd.Parameters.AddWithValue("@h", a.HoursSpent);
            cmd.Parameters.AddWithValue("@ad", a.ActivityDate);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM LecturerActivities WHERE ActivityID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public class EvaluationController
    {
        public List<EvaluationCriteria> GetCriteria()
        {
            var list = new List<EvaluationCriteria>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT * FROM EvaluationCriteria ORDER BY CriteriaName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new EvaluationCriteria
                {
                    CriteriaID = r.GetInt32("CriteriaID"),
                    CriteriaName = r.GetString("CriteriaName"),
                    MaxScore = r.GetDecimal("MaxScore"),
                    Weight = r.GetDecimal("Weight")
                });
            return list;
        }

        public List<Evaluation> GetEvaluations(int? lecturerID = null, int? termID = null)
        {
            var list = new List<Evaluation>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT e.*, l.FullName AS LecturerName, t.TermName,
                                  u.FullName AS EvaluatedByName
                           FROM Evaluations e
                           JOIN Lecturers l ON l.LecturerID = e.LecturerID
                           JOIN AcademicTerms t ON t.TermID = e.TermID
                           JOIN Users u ON u.UserID = e.EvaluatedByUserID
                           WHERE (@lid IS NULL OR e.LecturerID = @lid)
                           ORDER BY e.EvaluationDate DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@lid", (object?)lecturerID ?? DBNull.Value);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Evaluation
                {
                    EvaluationID = r.GetInt32("EvaluationID"),
                    LecturerID = r.GetInt32("LecturerID"),
                    LecturerName = r.GetString("LecturerName"),
                    TermID = r.GetInt32("TermID"),
                    TermName = r.GetString("TermName"),
                    EvaluatedByUserID = r.GetInt32("EvaluatedByUserID"),
                    EvaluatedByName = r.GetString("EvaluatedByName"),
                    TotalScore = r.IsDBNull(r.GetOrdinal("TotalScore")) ? null : r.GetDecimal("TotalScore"),
                    EvaluationDate = r.GetDateTime("EvaluationDate"),
                    Remarks = r.IsDBNull(r.GetOrdinal("Remarks")) ? "" : r.GetString("Remarks")
                });
            return list;
        }

        public int CreateEvaluation(Evaluation e)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                @"INSERT INTO Evaluations (LecturerID,TermID,EvaluatedByUserID,TotalScore,Remarks)
                  VALUES (@l,@t,@u,@s,@r); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@l", e.LecturerID);
            cmd.Parameters.AddWithValue("@t", e.TermID);
            cmd.Parameters.AddWithValue("@u", e.EvaluatedByUserID);
            cmd.Parameters.AddWithValue("@s", (object?)e.TotalScore ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@r", e.Remarks);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void SaveScore(EvaluationScore s)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO EvaluationScores (EvaluationID,CriteriaID,Score) VALUES (@e,@c,@s)", conn);
            cmd.Parameters.AddWithValue("@e", s.EvaluationID);
            cmd.Parameters.AddWithValue("@c", s.CriteriaID);
            cmd.Parameters.AddWithValue("@s", s.Score);
            cmd.ExecuteNonQuery();
        }

        public void UpdateTotalScore(int evaluationID, decimal total)
        {
            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE Evaluations SET TotalScore=@s WHERE EvaluationID=@id", conn);
            cmd.Parameters.AddWithValue("@s", total);
            cmd.Parameters.AddWithValue("@id", evaluationID);
            cmd.ExecuteNonQuery();
        }

        public List<EvaluationScore> GetScores(int evaluationID)
        {
            var list = new List<EvaluationScore>();
            using var conn = DBConnection.GetConnection();
            conn.Open();
            string sql = @"SELECT es.*, ec.CriteriaName, ec.MaxScore, ec.Weight
                           FROM EvaluationScores es
                           JOIN EvaluationCriteria ec ON ec.CriteriaID = es.CriteriaID
                           WHERE es.EvaluationID = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", evaluationID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new EvaluationScore
                {
                    ScoreID = r.GetInt32("ScoreID"),
                    EvaluationID = r.GetInt32("EvaluationID"),
                    CriteriaID = r.GetInt32("CriteriaID"),
                    CriteriaName = r.GetString("CriteriaName"),
                    MaxScore = r.GetDecimal("MaxScore"),
                    Weight = r.GetDecimal("Weight"),
                    Score = r.GetDecimal("Score")
                });
            return list;
        }
    }
}

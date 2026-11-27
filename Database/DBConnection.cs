using MySql.Data.MySqlClient;

namespace AcademicWorkloadSystem.Database
{
    public static class DBConnection
    {
        private const string ConnectionString =
            "Server=localhost;Port=3306;Database=academic_workload;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch { return false; }
        }
    }
}

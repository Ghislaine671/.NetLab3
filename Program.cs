using AcademicWorkloadSystem.Database;
using AcademicWorkloadSystem.Views;

namespace AcademicWorkloadSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!DBConnection.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to the database.\n\n" +
                    "Please make sure:\n" +
                    "  1. XAMPP is running\n" +
                    "  2. MySQL service is started\n" +
                    "  3. The database 'academic_workload' exists\n\n" +
                    "Run the file: Database/schema.sql in phpMyAdmin first.",
                    "Database Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}

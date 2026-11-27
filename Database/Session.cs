namespace AcademicWorkloadSystem.Database
{
    public static class Session
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; } = "";
        public static string Email { get; set; } = "";
        public static string Role { get; set; } = "";
        public static int? LecturerID { get; set; }

        public static bool IsAdmin => Role == "Admin";
        public static bool IsHOD => Role == "HOD";
        public static bool IsLecturer => Role == "Lecturer";

        public static void Clear()
        {
            UserID = 0;
            FullName = "";
            Email = "";
            Role = "";
            LecturerID = null;
        }
    }
}

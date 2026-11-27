namespace AcademicWorkloadSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class Department
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = "";
        public string DepartmentCode { get; set; } = "";
        public override string ToString() => DepartmentName;
    }

    public class Lecturer
    {
        public int LecturerID { get; set; }
        public int UserID { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Qualification { get; set; } = "";
        public string Specialization { get; set; } = "";
        public int MaxWorkloadHours { get; set; } = 40;
        public override string ToString() => FullName;
    }

    public class Course
    {
        public int CourseID { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = "";
        public string CourseName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public int CreditHours { get; set; }
        public override string ToString() => $"{CourseCode} - {CourseName}";
    }

    public class AcademicTerm
    {
        public int TermID { get; set; }
        public string TermName { get; set; } = "";
        public string AcademicYear { get; set; } = "";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public override string ToString() => $"{TermName} ({AcademicYear})";
    }

    public class WorkloadAssignment
    {
        public int AssignmentID { get; set; }
        public int LecturerID { get; set; }
        public string LecturerName { get; set; } = "";
        public int CourseID { get; set; }
        public string CourseName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public int TermID { get; set; }
        public string TermName { get; set; } = "";
        public decimal HoursPerWeek { get; set; }
        public DateTime AssignedDate { get; set; }
    }

    public class LecturerActivity
    {
        public int ActivityID { get; set; }
        public int LecturerID { get; set; }
        public string LecturerName { get; set; } = "";
        public int TermID { get; set; }
        public string TermName { get; set; } = "";
        public string ActivityType { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal HoursSpent { get; set; }
        public DateTime ActivityDate { get; set; }
    }

    public class EvaluationCriteria
    {
        public int CriteriaID { get; set; }
        public string CriteriaName { get; set; } = "";
        public decimal MaxScore { get; set; }
        public decimal Weight { get; set; }
        public override string ToString() => CriteriaName;
    }

    public class Evaluation
    {
        public int EvaluationID { get; set; }
        public int LecturerID { get; set; }
        public string LecturerName { get; set; } = "";
        public int TermID { get; set; }
        public string TermName { get; set; } = "";
        public int EvaluatedByUserID { get; set; }
        public string EvaluatedByName { get; set; } = "";
        public decimal? TotalScore { get; set; }
        public DateTime EvaluationDate { get; set; }
        public string Remarks { get; set; } = "";
    }

    public class EvaluationScore
    {
        public int ScoreID { get; set; }
        public int EvaluationID { get; set; }
        public int CriteriaID { get; set; }
        public string CriteriaName { get; set; } = "";
        public decimal MaxScore { get; set; }
        public decimal Weight { get; set; }
        public decimal Score { get; set; }
    }

    public class Notification
    {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; } = "";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

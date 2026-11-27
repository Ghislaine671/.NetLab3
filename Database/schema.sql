CREATE DATABASE IF NOT EXISTS academic_workload;
USE academic_workload;

CREATE TABLE IF NOT EXISTS Departments (
    DepartmentID INT AUTO_INCREMENT PRIMARY KEY,
    DepartmentName VARCHAR(100) NOT NULL,
    DepartmentCode VARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role ENUM('Admin','HOD','Lecturer') NOT NULL,
    IsActive TINYINT(1) DEFAULT 1,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS Lecturers (
    LecturerID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    DepartmentID INT NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Qualification VARCHAR(100),
    Specialization VARCHAR(100),
    MaxWorkloadHours INT DEFAULT 40,
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

CREATE TABLE IF NOT EXISTS Courses (
    CourseID INT AUTO_INCREMENT PRIMARY KEY,
    DepartmentID INT NOT NULL,
    CourseName VARCHAR(100) NOT NULL,
    CourseCode VARCHAR(20) NOT NULL UNIQUE,
    CreditHours INT NOT NULL,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

CREATE TABLE IF NOT EXISTS AcademicTerms (
    TermID INT AUTO_INCREMENT PRIMARY KEY,
    TermName VARCHAR(50) NOT NULL,
    AcademicYear VARCHAR(20) NOT NULL,
    StartDate DATE,
    EndDate DATE
);

CREATE TABLE IF NOT EXISTS WorkloadAssignments (
    AssignmentID INT AUTO_INCREMENT PRIMARY KEY,
    LecturerID INT NOT NULL,
    CourseID INT NOT NULL,
    TermID INT NOT NULL,
    HoursPerWeek DECIMAL(5,2) NOT NULL,
    AssignedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (LecturerID) REFERENCES Lecturers(LecturerID),
    FOREIGN KEY (CourseID) REFERENCES Courses(CourseID),
    FOREIGN KEY (TermID) REFERENCES AcademicTerms(TermID)
);

CREATE TABLE IF NOT EXISTS LecturerActivities (
    ActivityID INT AUTO_INCREMENT PRIMARY KEY,
    LecturerID INT NOT NULL,
    TermID INT NOT NULL,
    ActivityType ENUM('Teaching','Research','Supervision','Administrative') NOT NULL,
    Description VARCHAR(255),
    HoursSpent DECIMAL(5,2) NOT NULL,
    ActivityDate DATE NOT NULL,
    FOREIGN KEY (LecturerID) REFERENCES Lecturers(LecturerID),
    FOREIGN KEY (TermID) REFERENCES AcademicTerms(TermID)
);

CREATE TABLE IF NOT EXISTS EvaluationCriteria (
    CriteriaID INT AUTO_INCREMENT PRIMARY KEY,
    CriteriaName VARCHAR(100) NOT NULL,
    MaxScore DECIMAL(5,2) NOT NULL,
    Weight DECIMAL(5,2) NOT NULL
);

CREATE TABLE IF NOT EXISTS Evaluations (
    EvaluationID INT AUTO_INCREMENT PRIMARY KEY,
    LecturerID INT NOT NULL,
    TermID INT NOT NULL,
    EvaluatedByUserID INT NOT NULL,
    TotalScore DECIMAL(5,2),
    EvaluationDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    Remarks TEXT,
    FOREIGN KEY (LecturerID) REFERENCES Lecturers(LecturerID),
    FOREIGN KEY (TermID) REFERENCES AcademicTerms(TermID),
    FOREIGN KEY (EvaluatedByUserID) REFERENCES Users(UserID)
);

CREATE TABLE IF NOT EXISTS EvaluationScores (
    ScoreID INT AUTO_INCREMENT PRIMARY KEY,
    EvaluationID INT NOT NULL,
    CriteriaID INT NOT NULL,
    Score DECIMAL(5,2) NOT NULL,
    FOREIGN KEY (EvaluationID) REFERENCES Evaluations(EvaluationID) ON DELETE CASCADE,
    FOREIGN KEY (CriteriaID) REFERENCES EvaluationCriteria(CriteriaID)
);

CREATE TABLE IF NOT EXISTS Notifications (
    NotificationID INT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NOT NULL,
    Message TEXT NOT NULL,
    IsRead TINYINT(1) DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);

-- Default admin account (password: Admin@123)
INSERT IGNORE INTO Users (FullName, Email, PasswordHash, Role)
VALUES ('System Administrator', 'admin@university.edu',
        SHA2('Admin@123', 256), 'Admin');

-- Sample department
INSERT IGNORE INTO Departments (DepartmentName, DepartmentCode)
VALUES ('Computer Science', 'CS');

-- Sample evaluation criteria
INSERT IGNORE INTO EvaluationCriteria (CriteriaName, MaxScore, Weight) VALUES
('Teaching Quality', 100, 0.40),
('Research Output', 100, 0.30),
('Student Supervision', 100, 0.20),
('Administrative Duties', 100, 0.10);

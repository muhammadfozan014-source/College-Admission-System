-- ITM College Admission Management System
-- SQL Server Database Schema

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ITMCollegeDB')
BEGIN
    CREATE DATABASE ITMCollegeDB;
END
GO

USE ITMCollegeDB;
GO

-- =============================================
-- 1. ADMIN TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Admin')
BEGIN
    CREATE TABLE Admin (
        AdminID INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) UNIQUE NOT NULL,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        Email NVARCHAR(100),
        CreatedDate DATETIME DEFAULT GETDATE(),
        LastLogin DATETIME
    );
END
GO

-- =============================================
-- 2. DEPARTMENT TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Department')
BEGIN
    CREATE TABLE Department (
        DepartmentID INT PRIMARY KEY IDENTITY(1,1),
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
        DepartmentCode NVARCHAR(10) UNIQUE,
        Description NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 3. COURSE TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Course')
BEGIN
    CREATE TABLE Course (
        CourseID INT PRIMARY KEY IDENTITY(1,1),
        CourseName NVARCHAR(100) NOT NULL,
        CourseCode NVARCHAR(20) UNIQUE NOT NULL,
        Duration INT, -- in months
        Fees DECIMAL(10, 2),
        Description NVARCHAR(MAX),
        Eligibility NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 4. FACULTY TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Faculty')
BEGIN
    CREATE TABLE Faculty (
        FacultyID INT PRIMARY KEY IDENTITY(1,1),
        FacultyName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100),
        Phone NVARCHAR(20),
        Qualification NVARCHAR(100),
        DepartmentID INT NOT NULL,
        Specialization NVARCHAR(100),
        JoiningDate DATE,
        Address NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1,
        FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID)
    );
END
GO

-- =============================================
-- 5. FACILITY TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Facility')
BEGIN
    CREATE TABLE Facility (
        FacilityID INT PRIMARY KEY IDENTITY(1,1),
        FacilityName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(MAX),
        Capacity INT,
        InchargePersonName NVARCHAR(100),
        InchargePhone NVARCHAR(20),
        ImagePath NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 6. EVENT TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Event')
BEGIN
    CREATE TABLE Event (
        EventID INT PRIMARY KEY IDENTITY(1,1),
        EventName NVARCHAR(100) NOT NULL,
        EventDate DATETIME NOT NULL,
        Location NVARCHAR(100),
        Description NVARCHAR(MAX),
        Organizer NVARCHAR(100),
        ImagePath NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 7. ACHIEVEMENT TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Achievement')
BEGIN
    CREATE TABLE Achievement (
        AchievementID INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(MAX),
        AchievementDate DATE,
        Category NVARCHAR(50),
        ImagePath NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 8. STUDENT TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Student')
BEGIN
    CREATE TABLE Student (
        StudentID INT PRIMARY KEY IDENTITY(1,1),
        UniqueStudentID NVARCHAR(20) UNIQUE NOT NULL,
        StudentName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100),
        Phone NVARCHAR(20),
        RegistrationDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1,
        IsRegistered BIT DEFAULT 0
    );
END
GO

-- =============================================
-- 9. ADMISSION TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Admission')
BEGIN
    CREATE TABLE Admission (
        AdmissionID INT PRIMARY KEY IDENTITY(1,1),
        RegistrationNumber NVARCHAR(20) UNIQUE NOT NULL,
        StudentName NVARCHAR(100) NOT NULL,
        FatherName NVARCHAR(100) NOT NULL,
        MotherName NVARCHAR(100) NOT NULL,
        DateOfBirth DATE NOT NULL,
        Gender NVARCHAR(10),
        ResidentialAddress NVARCHAR(MAX),
        PermanentAddress NVARCHAR(MAX),
        Stream NVARCHAR(50),
        Field NVARCHAR(100),
        SpecializedSubject NVARCHAR(100),
        OptionalSubject NVARCHAR(100),
        Email NVARCHAR(100),
        Phone NVARCHAR(20),
        AdmissionStatus NVARCHAR(20) DEFAULT 'Waiting', -- Waiting, Accepted, Rejected
        SubmissionDate DATETIME DEFAULT GETDATE(),
        ApprovalDate DATETIME,
        ApprovedBy INT,
        Remarks NVARCHAR(MAX),
        IsActive BIT DEFAULT 1,
        FOREIGN KEY (ApprovedBy) REFERENCES Admin(AdminID)
    );
END
GO

-- =============================================
-- 10. PREVIOUS EDUCATION TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PreviousEducation')
BEGIN
    CREATE TABLE PreviousEducation (
        EducationID INT PRIMARY KEY IDENTITY(1,1),
        AdmissionID INT NOT NULL,
        University NVARCHAR(100),
        EnrollmentNumber NVARCHAR(50),
        Center NVARCHAR(100),
        Stream NVARCHAR(50),
        Field NVARCHAR(100),
        MarksSecured DECIMAL(5, 2),
        OutOf DECIMAL(5, 2),
        ClassObtained NVARCHAR(20),
        FOREIGN KEY (AdmissionID) REFERENCES Admission(AdmissionID) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- 11. SPORTS DETAILS TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SportsDetails')
BEGIN
    CREATE TABLE SportsDetails (
        SportsID INT PRIMARY KEY IDENTITY(1,1),
        AdmissionID INT NOT NULL,
        SportName NVARCHAR(100),
        AchievementLevel NVARCHAR(100),
        Certificate NVARCHAR(MAX),
        FOREIGN KEY (AdmissionID) REFERENCES Admission(AdmissionID) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- 12. FEEDBACK TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Feedback')
BEGIN
    CREATE TABLE Feedback (
        FeedbackID INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100),
        Phone NVARCHAR(20),
        Subject NVARCHAR(200),
        Message NVARCHAR(MAX) NOT NULL,
        Rating INT,
        SubmissionDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 13. CONTACT US TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ContactInfo')
BEGIN
    CREATE TABLE ContactInfo (
        ContactID INT PRIMARY KEY IDENTITY(1,1),
        BranchName NVARCHAR(100) NOT NULL,
        Address NVARCHAR(MAX),
        City NVARCHAR(50),
        Phone NVARCHAR(20),
        Email NVARCHAR(100),
        MapLocation NVARCHAR(MAX),
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- =============================================
-- 14. NOTIFICATION TABLE
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notification')
BEGIN
    CREATE TABLE Notification (
        NotificationID INT PRIMARY KEY IDENTITY(1,1),
        StudentID INT,
        NotificationType NVARCHAR(50), -- Assignment, ExamTimetable, CollegeNotification
        Title NVARCHAR(200) NOT NULL,
        Message NVARCHAR(MAX),
        NotificationDate DATETIME DEFAULT GETDATE(),
        IsRead BIT DEFAULT 0,
        FOREIGN KEY (StudentID) REFERENCES Student(StudentID) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- INSERT SAMPLE DATA
-- =============================================

-- Sample Admin
INSERT INTO Admin (Username, PasswordHash, Email) 
VALUES ('admin', 'hashed_password', 'admin@itmcollege.com');

-- Sample Departments
INSERT INTO Department (DepartmentName, DepartmentCode, Description) 
VALUES 
('Chemistry', 'CHEM', 'Department of Chemistry'),
('French', 'FREN', 'Department of French'),
('Economics', 'ECON', 'Department of Economics'),
('Psychology', 'PSYC', 'Department of Psychology'),
('Geology', 'GEOL', 'Department of Geology'),
('Mathematics', 'MATH', 'Department of Mathematics');

-- Sample Facilities
INSERT INTO Facility (FacilityName, Description, Capacity, InchargePersonName, InchargePhone) 
VALUES 
('Canteen', 'College Canteen with healthy food options', 200, 'Mr. Sharma', '9876543210'),
('Hostel', 'Boys and Girls Hostel with modern facilities', 150, 'Ms. Patel', '9876543211'),
('Placement Center', 'Career and Placement Office', 50, 'Dr. Singh', '9876543212'),
('Gymkhana', 'Sports and Recreation Center', 300, 'Mr. Kumar', '9876543213'),
('Library', 'Central Library with Digital Resources', 500, 'Ms. Gupta', '9876543214'),
('Administrative Office', 'Main Administrative Office', 100, 'Mr. Verma', '9876543215');

-- Sample Contact Info
INSERT INTO ContactInfo (BranchName, Address, City, Phone, Email) 
VALUES 
('Main Campus', '123 College Road', 'Indore', '7314-234567', 'main@itmcollege.com'),
('North Branch', '456 North Avenue', 'Indore', '7314-234568', 'north@itmcollege.com'),
('South Branch', '789 South Street', 'Indore', '7314-234569', 'south@itmcollege.com');

PRINT 'Database and tables created successfully!';
GO

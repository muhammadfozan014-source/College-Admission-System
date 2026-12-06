-- Create Database
CREATE DATABASE CollegeAdmissionDB;
GO

USE CollegeAdmissionDB;
GO

-- Admin Table
CREATE TABLE Admin (
    AdminID INT PRIMARY KEY IDENTITY(1,1),
    AdminEmail NVARCHAR(100) NOT NULL UNIQUE,
    AdminPassword NVARCHAR(255) NOT NULL,
    AdminName NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Department Table
CREATE TABLE Department (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
    DepartmentDescription NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Faculty Table
CREATE TABLE Faculty (
    FacultyID INT PRIMARY KEY IDENTITY(1,1),
    FacultyName NVARCHAR(100) NOT NULL,
    Qualification NVARCHAR(100),
    Specialization NVARCHAR(100),
    DepartmentID INT NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID)
);

-- Course Table
CREATE TABLE Course (
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    CourseName NVARCHAR(100) NOT NULL,
    CourseCode NVARCHAR(50) NOT NULL UNIQUE,
    DepartmentID INT NOT NULL,
    Duration NVARCHAR(50),
    Description NVARCHAR(MAX),
    Eligibility NVARCHAR(MAX),
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (DepartmentID) REFERENCES Department(DepartmentID)
);

-- Facility Table
CREATE TABLE Facility (
    FacilityID INT PRIMARY KEY IDENTITY(1,1),
    FacilityName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX),
    Status NVARCHAR(50),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Event Table
CREATE TABLE Event (
    EventID INT PRIMARY KEY IDENTITY(1,1),
    EventName NVARCHAR(150) NOT NULL,
    EventDate DATETIME NOT NULL,
    Description NVARCHAR(MAX),
    Venue NVARCHAR(150),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Achievement Table
CREATE TABLE Achievement (
    AchievementID INT PRIMARY KEY IDENTITY(1,1),
    AchievementTitle NVARCHAR(150) NOT NULL,
    AchievementDescription NVARCHAR(MAX),
    AchievementDate DATETIME,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Student Table
CREATE TABLE Student (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    UniqueStudentID NVARCHAR(50) NOT NULL UNIQUE,
    StudentName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    DateOfBirth DATETIME,
    Gender NVARCHAR(20),
    Address NVARCHAR(MAX),
    City NVARCHAR(50),
    State NVARCHAR(50),
    Pincode NVARCHAR(10),
    RegistrationDate DATETIME DEFAULT GETDATE()
);

-- Admission Table
CREATE TABLE Admission (
    AdmissionID INT PRIMARY KEY IDENTITY(1,1),
    StudentName NVARCHAR(100) NOT NULL,
    FatherName NVARCHAR(100) NOT NULL,
    MotherName NVARCHAR(100) NOT NULL,
    DateOfBirth DATETIME NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    ResidentialAddress NVARCHAR(MAX) NOT NULL,
    PermanentAddress NVARCHAR(MAX) NOT NULL,
    AdmissionStream NVARCHAR(100) NOT NULL,
    SportsDetails NVARCHAR(MAX),
    RegistrationNumber NVARCHAR(50) UNIQUE,
    AdmissionStatus NVARCHAR(50) DEFAULT 'Waiting', -- Waiting, Accepted, Rejected
    SpecializedSubject NVARCHAR(100),
    OptionalSubject NVARCHAR(100),
    AdmissionDate DATETIME DEFAULT GETDATE(),
    UpdatedDate DATETIME
);

-- Previous Education Table
CREATE TABLE PreviousEducation (
    EducationID INT PRIMARY KEY IDENTITY(1,1),
    AdmissionID INT NOT NULL,
    UniversityName NVARCHAR(100) NOT NULL,
    EnrollmentNumber NVARCHAR(100) NOT NULL,
    Center NVARCHAR(100),
    Stream NVARCHAR(100),
    Field NVARCHAR(100),
    MarksSecured DECIMAL(5,2),
    TotalMarks DECIMAL(5,2),
    ClassObtained NVARCHAR(50),
    FOREIGN KEY (AdmissionID) REFERENCES Admission(AdmissionID)
);

-- Feedback Table
CREATE TABLE Feedback (
    FeedbackID INT PRIMARY KEY IDENTITY(1,1),
    FeedbackName NVARCHAR(100) NOT NULL,
    FeedbackEmail NVARCHAR(100) NOT NULL,
    FeedbackMessage NVARCHAR(MAX) NOT NULL,
    FeedbackDate DATETIME DEFAULT GETDATE()
);

-- Contact Us Table
CREATE TABLE ContactInfo (
    ContactID INT PRIMARY KEY IDENTITY(1,1),
    BranchName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(MAX),
    City NVARCHAR(50),
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    MapLocation NVARCHAR(MAX)
);

-- Insert Sample Admin
INSERT INTO Admin (AdminEmail, AdminPassword, AdminName) VALUES ('admin@itm.edu', 'admin123', 'Administrator');

-- Insert Departments
INSERT INTO Department (DepartmentName, DepartmentDescription) VALUES 
('Chemistry', 'Department of Chemistry'),
('French', 'Department of French Language'),
('Economics', 'Department of Economics'),
('Psychology', 'Department of Psychology'),
('Geology', 'Department of Geology'),
('Mathematics', 'Department of Mathematics');

-- Insert Sample Facilities
INSERT INTO Facility (FacilityName, Description, Status) VALUES 
('Canteen', 'College Canteen with quality food', 'Active'),
('Hostel', 'Boys and Girls Hostel Facilities', 'Active'),
('Placement Center', 'Career Development and Placement Center', 'Active'),
('Gymkhana', 'Sports and Gymnasium Facility', 'Active'),
('Library', 'Central Library with Digital Resources', 'Active'),
('Administrative Office', 'College Administration Building', 'Active');

-- Insert Sample Contact Info
INSERT INTO ContactInfo (BranchName, Address, City, Phone, Email) VALUES 
('ITM College - Main Campus', '123 Education Street', 'New Delhi', '+91-9876543210', 'info@itm.edu'),
('ITM College - North Branch', '456 Learning Avenue', 'Noida', '+91-9876543211', 'north@itm.edu');

GO

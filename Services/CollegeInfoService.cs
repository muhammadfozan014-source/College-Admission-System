using ITMCollege.DataAccess;
using ITMCollege.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ITMCollege.Services
{
    public class CollegeInfoService
    {
        // DEPARTMENT METHODS
        public static List<Department> GetAllDepartments()
        {
            List<Department> departments = new List<Department>();
            string query = "SELECT * FROM Department WHERE IsActive = 1 ORDER BY DepartmentName";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                departments.Add(new Department
                {
                    DepartmentID = (int)row["DepartmentID"],
                    DepartmentName = row["DepartmentName"].ToString(),
                    DepartmentCode = row["DepartmentCode"].ToString(),
                    Description = row["Description"].ToString()
                });
            }

            return departments;
        }

        public static Department GetDepartmentByID(int departmentID)
        {
            string query = "SELECT * FROM Department WHERE DepartmentID = @DepartmentID AND IsActive = 1";
            DataTable dt = DatabaseConnection.ExecuteQuery(query,
                new SqlParameter("@DepartmentID", departmentID));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Department
                {
                    DepartmentID = (int)row["DepartmentID"],
                    DepartmentName = row["DepartmentName"].ToString(),
                    DepartmentCode = row["DepartmentCode"].ToString(),
                    Description = row["Description"].ToString()
                };
            }

            return null;
        }

        // COURSE METHODS
        public static List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            string query = "SELECT * FROM Course WHERE IsActive = 1 ORDER BY CourseName";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                courses.Add(new Course
                {
                    CourseID = (int)row["CourseID"],
                    CourseName = row["CourseName"].ToString(),
                    CourseCode = row["CourseCode"].ToString(),
                    Duration = (int)row["Duration"],
                    Fees = (decimal)row["Fees"],
                    Description = row["Description"].ToString(),
                    Eligibility = row["Eligibility"].ToString()
                });
            }

            return courses;
        }

        // FACULTY METHODS
        public static List<Faculty> GetFacultyByDepartment(int departmentID)
        {
            List<Faculty> faculties = new List<Faculty>();
            string query = @"SELECT * FROM Faculty 
                           WHERE DepartmentID = @DepartmentID AND IsActive = 1 
                           ORDER BY FacultyName";

            DataTable dt = DatabaseConnection.ExecuteQuery(query,
                new SqlParameter("@DepartmentID", departmentID));

            foreach (DataRow row in dt.Rows)
            {
                faculties.Add(new Faculty
                {
                    FacultyID = (int)row["FacultyID"],
                    FacultyName = row["FacultyName"].ToString(),
                    Email = row["Email"].ToString(),
                    Phone = row["Phone"].ToString(),
                    Qualification = row["Qualification"].ToString(),
                    DepartmentID = (int)row["DepartmentID"],
                    Specialization = row["Specialization"].ToString()
                });
            }

            return faculties;
        }

        // FACILITY METHODS
        public static List<Facility> GetAllFacilities()
        {
            List<Facility> facilities = new List<Facility>();
            string query = "SELECT * FROM Facility WHERE IsActive = 1 ORDER BY FacilityName";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                facilities.Add(new Facility
                {
                    FacilityID = (int)row["FacilityID"],
                    FacilityName = row["FacilityName"].ToString(),
                    Description = row["Description"].ToString(),
                    Capacity = (int)row["Capacity"],
                    InchargePersonName = row["InchargePersonName"].ToString(),
                    InchargePhone = row["InchargePhone"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                });
            }

            return facilities;
        }

        // EVENT METHODS
        public static List<Event> GetUpcomingEvents()
        {
            List<Event> events = new List<Event>();
            string query = @"SELECT * FROM Event 
                           WHERE EventDate >= GETDATE() AND IsActive = 1 
                           ORDER BY EventDate ASC";

            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                events.Add(new Event
                {
                    EventID = (int)row["EventID"],
                    EventName = row["EventName"].ToString(),
                    EventDate = (DateTime)row["EventDate"],
                    Location = row["Location"].ToString(),
                    Description = row["Description"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                });
            }

            return events;
        }

        // ACHIEVEMENT METHODS
        public static List<Achievement> GetAllAchievements()
        {
            List<Achievement> achievements = new List<Achievement>();
            string query = @"SELECT * FROM Achievement WHERE IsActive = 1 ORDER BY AchievementDate DESC";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                achievements.Add(new Achievement
                {
                    AchievementID = (int)row["AchievementID"],
                    Title = row["Title"].ToString(),
                    Description = row["Description"].ToString(),
                    Category = row["Category"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                });
            }

            return achievements;
        }

        // CONTACT INFO METHODS
        public static List<ContactInfo> GetAllContactInfo()
        {
            List<ContactInfo> contacts = new List<ContactInfo>();
            string query = "SELECT * FROM ContactInfo WHERE IsActive = 1 ORDER BY BranchName";
            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                contacts.Add(new ContactInfo
                {
                    ContactID = (int)row["ContactID"],
                    BranchName = row["BranchName"].ToString(),
                    Address = row["Address"].ToString(),
                    City = row["City"].ToString(),
                    Phone = row["Phone"].ToString(),
                    Email = row["Email"].ToString()
                });
            }

            return contacts;
        }

        // FEEDBACK METHODS
        public static bool SubmitFeedback(Feedback feedback)
        {
            string query = @"INSERT INTO Feedback (Name, Email, Phone, Subject, Message, Rating, SubmissionDate, IsActive)
                           VALUES (@Name, @Email, @Phone, @Subject, @Message, @Rating, @SubmissionDate, 1)";

            return DatabaseConnection.ExecuteNonQuery(query,
                new SqlParameter("@Name", feedback.Name),
                new SqlParameter("@Email", feedback.Email),
                new SqlParameter("@Phone", feedback.Phone),
                new SqlParameter("@Subject", feedback.Subject),
                new SqlParameter("@Message", feedback.Message),
                new SqlParameter("@Rating", feedback.Rating),
                new SqlParameter("@SubmissionDate", DateTime.Now));
        }
    }
}

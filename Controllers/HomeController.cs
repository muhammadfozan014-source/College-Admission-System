using ITMCollege.Models;
using ITMCollege.Services;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ITMCollege.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            var upcomingEvents = CollegeInfoService.GetUpcomingEvents();
            var achievements = CollegeInfoService.GetAllAchievements();
            
            ViewBag.Events = upcomingEvents;
            ViewBag.Achievements = achievements;
            
            return View();
        }

        public ActionResult Courses()
        {
            var courses = CollegeInfoService.GetAllCourses();
            return View(courses);
        }

        public ActionResult Departments()
        {
            var departments = CollegeInfoService.GetAllDepartments();
            return View(departments);
        }

        public ActionResult DepartmentDetails(int id)
        {
            var department = CollegeInfoService.GetDepartmentByID(id);
            if (department == null)
            {
                return HttpNotFound();
            }

            var faculty = CollegeInfoService.GetFacultyByDepartment(id);
            ViewBag.Faculty = faculty;
            
            return View(department);
        }

        public ActionResult Faculty()
        {
            var departments = CollegeInfoService.GetAllDepartments();
            return View(departments);
        }

        public ActionResult Facilities()
        {
            var facilities = CollegeInfoService.GetAllFacilities();
            return View(facilities);
        }

        public ActionResult ContactUs()
        {
            var contactInfo = CollegeInfoService.GetAllContactInfo();
            return View(contactInfo);
        }

        [HttpGet]
        public ActionResult Feedback()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Feedback(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                bool success = CollegeInfoService.SubmitFeedback(feedback);
                if (success)
                {
                    ViewBag.Message = "Thank you for your feedback!";
                    return View();
                }
                else
                {
                    ViewBag.Error = "Failed to submit feedback";
                }
            }
            return View(feedback);
        }

        public ActionResult About()
        {
            return View();
        }
    }
}

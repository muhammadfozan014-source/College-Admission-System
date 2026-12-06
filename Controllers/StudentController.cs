using ITMCollege.Models;
using ITMCollege.Services;
using System;
using System.Web.Mvc;

namespace ITMCollege.Controllers
{
    public class StudentController : Controller
    {
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(Student student)
        {
            if (ModelState.IsValid)
            {
                var result = StudentService.RegisterStudent(
                    student.UniqueStudentID,
                    student.StudentName,
                    student.Email,
                    student.Phone
                );

                if (result.Success)
                {
                    ViewBag.Message = result.Message;
                    return RedirectToAction("Dashboard", new { id = student.UniqueStudentID });
                }
                else
                {
                    ViewBag.Error = result.Message;
                }
            }
            return View(student);
        }

        public ActionResult Dashboard(string id)
        {
            var student = StudentService.GetStudent(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            return View(student);
        }
    }
}

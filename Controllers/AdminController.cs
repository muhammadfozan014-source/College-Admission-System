using ITMCollege.Models;
using ITMCollege.Services;
using System;
using System.Web.Mvc;

namespace ITMCollege.Controllers
{
    public class AdminController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var result = AuthenticationService.AuthenticateAdmin(username, password);

            if (result.Success)
            {
                Session["AdminID"] = result.AdminID;
                Session["AdminName"] = result.AdminName;
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = result.Message;
            }

            return View();
        }

        [Authorize]
        public ActionResult Dashboard()
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login");
            }

            var admissions = AdmissionService.GetAllAdmissions();
            return View(admissions);
        }

        [Authorize]
        public ActionResult ViewAdmission(int id)
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login");
            }

            // Fetch specific admission by ID
            var admissions = AdmissionService.GetAllAdmissions();
            // Find the admission with matching ID
            foreach (var admission in admissions)
            {
                if (admission.AdmissionID == id)
                {
                    return View(admission);
                }
            }

            return HttpNotFound();
        }

        [Authorize]
        [HttpPost]
        public ActionResult ApproveAdmission(int admissionID, string remarks)
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login");
            }

            // Get admission and update status
            var admissions = AdmissionService.GetAllAdmissions();
            foreach (var admission in admissions)
            {
                if (admission.AdmissionID == admissionID)
                {
                    var result = AdmissionService.UpdateAdmissionStatus(
                        admission.RegistrationNumber,
                        "Accepted",
                        (int)Session["AdminID"],
                        remarks
                    );

                    if (result.Success)
                    {
                        return RedirectToAction("Dashboard");
                    }
                }
            }

            return HttpNotFound();
        }

        [Authorize]
        [HttpPost]
        public ActionResult RejectAdmission(int admissionID, string remarks)
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login");
            }

            var admissions = AdmissionService.GetAllAdmissions();
            foreach (var admission in admissions)
            {
                if (admission.AdmissionID == admissionID)
                {
                    var result = AdmissionService.UpdateAdmissionStatus(
                        admission.RegistrationNumber,
                        "Rejected",
                        (int)Session["AdminID"],
                        remarks
                    );

                    if (result.Success)
                    {
                        return RedirectToAction("Dashboard");
                    }
                }
            }

            return HttpNotFound();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }

    public class AuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["AdminID"] == null)
            {
                filterContext.Result = new RedirectResult("~/Admin/Login");
            }
        }
    }
}

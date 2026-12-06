using ITMCollege.Models;
using ITMCollege.Services;
using System;
using System.Web.Mvc;

namespace ITMCollege.Controllers
{
    public class AdmissionController : Controller
    {
        [HttpGet]
        public ActionResult DownloadForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Online()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Online(Admission admission)
        {
            if (ModelState.IsValid)
            {
                var result = AdmissionService.SubmitAdmission(admission);

                if (result.Success)
                {
                    ViewBag.Message = "Admission form submitted successfully";
                    ViewBag.RegistrationNumber = result.RegistrationNumber;
                    return View("SubmissionSuccess", result);
                }
                else
                {
                    ViewBag.Error = result.Message;
                }
            }
            return View(admission);
        }

        [HttpGet]
        public ActionResult CheckStatus()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CheckStatus(string registrationNumber)
        {
            var admission = AdmissionService.GetAdmissionStatus(registrationNumber);

            if (admission != null)
            {
                return View("StatusResult", admission);
            }
            else
            {
                ViewBag.Error = "Registration number not found";
                return View();
            }
        }

        public ActionResult SelectSubjects(string registrationNumber)
        {
            var admission = AdmissionService.GetAdmissionStatus(registrationNumber);

            if (admission == null || admission.AdmissionStatus != "Accepted")
            {
                ViewBag.Error = "You are not eligible to select subjects";
                return RedirectToAction("CheckStatus");
            }

            return View(admission);
        }

        [HttpPost]
        public ActionResult SaveSubjects(string registrationNumber, string specializedSubject, string optionalSubject)
        {
            var result = AdmissionService.UpdateSubjects(registrationNumber, specializedSubject, optionalSubject);

            if (result.Success)
            {
                return RedirectToAction("PrintForm", new { registrationNumber = registrationNumber });
            }
            else
            {
                ViewBag.Error = result.Message;
                return RedirectToAction("CheckStatus");
            }
        }

        public ActionResult PrintForm(string registrationNumber)
        {
            var admission = AdmissionService.GetAdmissionStatus(registrationNumber);

            if (admission == null)
            {
                return HttpNotFound();
            }

            return View(admission);
        }
    }
}

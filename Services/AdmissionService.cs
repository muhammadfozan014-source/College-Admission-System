using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ITMCollege.Models;
using ITMCollege.DAL;

namespace ITMCollege.Services
{
    public class AdmissionService
    {
        private AdmissionRepository _admissionRepository;

        public AdmissionService()
        {
            _admissionRepository = new AdmissionRepository();
        }

        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string Message { get; set; }
        }

        public ValidationResult ValidateAdmissionForm(Admission admission)
        {
            if (string.IsNullOrWhiteSpace(admission.StudentName))
                return new ValidationResult { IsValid = false, Message = "Student name is required" };

            if (string.IsNullOrWhiteSpace(admission.FatherName))
                return new ValidationResult { IsValid = false, Message = "Father's name is required" };

            if (string.IsNullOrWhiteSpace(admission.MotherName))
                return new ValidationResult { IsValid = false, Message = "Mother's name is required" };

            if (admission.DateOfBirth == DateTime.MinValue)
                return new ValidationResult { IsValid = false, Message = "Date of birth is required" };

            if (admission.DateOfBirth > DateTime.Now)
                return new ValidationResult { IsValid = false, Message = "Invalid date of birth" };

            if (string.IsNullOrWhiteSpace(admission.Gender))
                return new ValidationResult { IsValid = false, Message = "Gender is required" };

            if (string.IsNullOrWhiteSpace(admission.ResidentialAddress))
                return new ValidationResult { IsValid = false, Message = "Residential address is required" };

            if (string.IsNullOrWhiteSpace(admission.PermanentAddress))
                return new ValidationResult { IsValid = false, Message = "Permanent address is required" };

            if (!IsValidEmail(admission.Email))
                return new ValidationResult { IsValid = false, Message = "Invalid email format" };

            return new ValidationResult { IsValid = true, Message = "Validation successful" };
        }

        public string SubmitAdmission(Admission admission)
        {
            try
            {
                ValidationResult validation = ValidateAdmissionForm(admission);
                if (!validation.IsValid)
                    throw new Exception(validation.Message);

                return _admissionRepository.SubmitAdmission(admission);
            }
            catch (Exception ex)
            {
                throw new Exception("Error submitting admission: " + ex.Message);
            }
        }

        public Admission GetAdmissionStatus(string registrationNumber)
        {
            try
            {
                return _admissionRepository.GetAdmissionByRegistrationNumber(registrationNumber);
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving admission: " + ex.Message);
            }
        }

        public bool UpdateAdmissionStatus(int admissionID, string status, string remarks, int adminID)
        {
            try
            {
                if (status != "Accepted" && status != "Rejected" && status != "Waiting")
                    throw new Exception("Invalid status");

                return _admissionRepository.UpdateAdmissionStatus(admissionID, status, remarks, adminID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating admission: " + ex.Message);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}

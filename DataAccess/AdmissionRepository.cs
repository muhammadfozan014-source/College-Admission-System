using ITMCollege.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ITMCollege.DataAccess
{
    public class AdmissionRepository
    {
        public static string SubmitAdmission(Admission admission)
        {
            string registrationNumber = GenerateRegistrationNumber();

            string query = @"INSERT INTO Admission 
                           (RegistrationNumber, StudentName, FatherName, MotherName, DateOfBirth, Gender, 
                            ResidentialAddress, PermanentAddress, Stream, Field, Email, Phone, 
                            AdmissionStatus, SubmissionDate, IsActive)
                           VALUES 
                           (@RegistrationNumber, @StudentName, @FatherName, @MotherName, @DateOfBirth, @Gender,
                            @ResidentialAddress, @PermanentAddress, @Stream, @Field, @Email, @Phone,
                            'Waiting', @SubmissionDate, 1)";

            bool success = DatabaseConnection.ExecuteNonQuery(query,
                new SqlParameter("@RegistrationNumber", registrationNumber),
                new SqlParameter("@StudentName", admission.StudentName),
                new SqlParameter("@FatherName", admission.FatherName),
                new SqlParameter("@MotherName", admission.MotherName),
                new SqlParameter("@DateOfBirth", admission.DateOfBirth),
                new SqlParameter("@Gender", admission.Gender),
                new SqlParameter("@ResidentialAddress", admission.ResidentialAddress),
                new SqlParameter("@PermanentAddress", admission.PermanentAddress),
                new SqlParameter("@Stream", admission.Stream),
                new SqlParameter("@Field", admission.Field),
                new SqlParameter("@Email", admission.Email),
                new SqlParameter("@Phone", admission.Phone),
                new SqlParameter("@SubmissionDate", DateTime.Now));

            return success ? registrationNumber : null;
        }

        public static Admission GetAdmissionByRegistrationNumber(string registrationNumber)
        {
            string query = @"SELECT * FROM Admission 
                           WHERE RegistrationNumber = @RegistrationNumber AND IsActive = 1";

            DataTable dt = DatabaseConnection.ExecuteQuery(query,
                new SqlParameter("@RegistrationNumber", registrationNumber));

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return MapAdmissionFromDataRow(row);
            }

            return null;
        }

        public static bool UpdateAdmissionStatus(string registrationNumber, string status, int adminID, string remarks)
        {
            string query = @"UPDATE Admission 
                           SET AdmissionStatus = @Status, ApprovalDate = @ApprovalDate, 
                               ApprovedBy = @ApprovedBy, Remarks = @Remarks
                           WHERE RegistrationNumber = @RegistrationNumber";

            return DatabaseConnection.ExecuteNonQuery(query,
                new SqlParameter("@Status", status),
                new SqlParameter("@ApprovalDate", DateTime.Now),
                new SqlParameter("@ApprovedBy", adminID),
                new SqlParameter("@Remarks", remarks),
                new SqlParameter("@RegistrationNumber", registrationNumber));
        }

        public static bool UpdateAdmissionSubjects(string registrationNumber, string specializedSubject, string optionalSubject)
        {
            string query = @"UPDATE Admission 
                           SET SpecializedSubject = @SpecializedSubject, OptionalSubject = @OptionalSubject
                           WHERE RegistrationNumber = @RegistrationNumber";

            return DatabaseConnection.ExecuteNonQuery(query,
                new SqlParameter("@SpecializedSubject", specializedSubject),
                new SqlParameter("@OptionalSubject", optionalSubject),
                new SqlParameter("@RegistrationNumber", registrationNumber));
        }

        public static List<Admission> GetAllAdmissions()
        {
            List<Admission> admissions = new List<Admission>();
            string query = @"SELECT * FROM Admission WHERE IsActive = 1 ORDER BY SubmissionDate DESC";

            DataTable dt = DatabaseConnection.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                admissions.Add(MapAdmissionFromDataRow(row));
            }

            return admissions;
        }

        public static List<Admission> GetAdmissionsByStatus(string status)
        {
            List<Admission> admissions = new List<Admission>();
            string query = @"SELECT * FROM Admission 
                           WHERE AdmissionStatus = @Status AND IsActive = 1 
                           ORDER BY SubmissionDate DESC";

            DataTable dt = DatabaseConnection.ExecuteQuery(query,
                new SqlParameter("@Status", status));

            foreach (DataRow row in dt.Rows)
            {
                admissions.Add(MapAdmissionFromDataRow(row));
            }

            return admissions;
        }

        private static Admission MapAdmissionFromDataRow(DataRow row)
        {
            return new Admission
            {
                AdmissionID = (int)row["AdmissionID"],
                RegistrationNumber = row["RegistrationNumber"].ToString(),
                StudentName = row["StudentName"].ToString(),
                FatherName = row["FatherName"].ToString(),
                MotherName = row["MotherName"].ToString(),
                DateOfBirth = (DateTime)row["DateOfBirth"],
                Gender = row["Gender"].ToString(),
                ResidentialAddress = row["ResidentialAddress"].ToString(),
                PermanentAddress = row["PermanentAddress"].ToString(),
                Stream = row["Stream"].ToString(),
                Field = row["Field"].ToString(),
                SpecializedSubject = row["SpecializedSubject"] != DBNull.Value ? row["SpecializedSubject"].ToString() : null,
                OptionalSubject = row["OptionalSubject"] != DBNull.Value ? row["OptionalSubject"].ToString() : null,
                Email = row["Email"].ToString(),
                Phone = row["Phone"].ToString(),
                AdmissionStatus = row["AdmissionStatus"].ToString(),
                SubmissionDate = (DateTime)row["SubmissionDate"],
                ApprovalDate = row["ApprovalDate"] != DBNull.Value ? (DateTime)row["ApprovalDate"] : null,
                IsActive = (bool)row["IsActive"]
            };
        }

        private static string GenerateRegistrationNumber()
        {
            string prefix = "ITM" + DateTime.Now.Year;
            object lastNumber = DatabaseConnection.ExecuteScalar(
                "SELECT MAX(CAST(SUBSTRING(RegistrationNumber, 8, LEN(RegistrationNumber)) AS INT)) FROM Admission");

            int nextNumber = (lastNumber == DBNull.Value) ? 1 : ((int)lastNumber) + 1;
            return prefix + nextNumber.ToString("D4");
        }
    }
}

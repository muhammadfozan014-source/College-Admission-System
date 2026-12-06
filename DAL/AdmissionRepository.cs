using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITMCollege.Models;

namespace ITMCollege.DAL
{
    public class AdmissionRepository
    {
        private DatabaseConnection _dbConnection;

        public AdmissionRepository()
        {
            _dbConnection = new DatabaseConnection();
        }

        public string SubmitAdmission(Admission admission)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    connection.Open();

                    // Generate unique registration number
                    string registrationNumber = "REG" + DateTime.Now.ToString("yyyyMMddHHmmss");

                    string query = @"INSERT INTO Admission 
                        (StudentName, FatherName, MotherName, DateOfBirth, Gender, ResidentialAddress, 
                         PermanentAddress, Stream, Field, Email, Phone, AdmissionStatus, RegistrationNumber, SubmissionDate, IsActive) 
                        VALUES 
                        (@StudentName, @FatherName, @MotherName, @DateOfBirth, @Gender, @ResidentialAddress, 
                         @PermanentAddress, @Stream, @Field, @Email, @Phone, @AdmissionStatus, @RegistrationNumber, @SubmissionDate, @IsActive)";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@StudentName", admission.StudentName ?? "");
                    cmd.Parameters.AddWithValue("@FatherName", admission.FatherName ?? "");
                    cmd.Parameters.AddWithValue("@MotherName", admission.MotherName ?? "");
                    cmd.Parameters.AddWithValue("@DateOfBirth", admission.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Gender", admission.Gender ?? "");
                    cmd.Parameters.AddWithValue("@ResidentialAddress", admission.ResidentialAddress ?? "");
                    cmd.Parameters.AddWithValue("@PermanentAddress", admission.PermanentAddress ?? "");
                    cmd.Parameters.AddWithValue("@Stream", admission.Stream ?? "");
                    cmd.Parameters.AddWithValue("@Field", admission.Field ?? "");
                    cmd.Parameters.AddWithValue("@Email", admission.Email ?? "");
                    cmd.Parameters.AddWithValue("@Phone", admission.Phone ?? "");
                    cmd.Parameters.AddWithValue("@AdmissionStatus", "Waiting");
                    cmd.Parameters.AddWithValue("@RegistrationNumber", registrationNumber);
                    cmd.Parameters.AddWithValue("@SubmissionDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IsActive", 1);

                    cmd.ExecuteNonQuery();
                    return registrationNumber;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error submitting admission: " + ex.Message);
            }
        }

        public Admission GetAdmissionByRegistrationNumber(string registrationNumber)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM Admission WHERE RegistrationNumber = @RegistrationNumber";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@RegistrationNumber", registrationNumber);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        return new Admission
                        {
                            AdmissionID = (int)reader["AdmissionID"],
                            RegistrationNumber = reader["RegistrationNumber"].ToString(),
                            StudentName = reader["StudentName"].ToString(),
                            FatherName = reader["FatherName"].ToString(),
                            MotherName = reader["MotherName"].ToString(),
                            DateOfBirth = (DateTime)reader["DateOfBirth"],
                            Gender = reader["Gender"].ToString(),
                            ResidentialAddress = reader["ResidentialAddress"].ToString(),
                            PermanentAddress = reader["PermanentAddress"].ToString(),
                            Stream = reader["Stream"].ToString(),
                            AdmissionStatus = reader["AdmissionStatus"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            SpecializedSubject = reader["SpecializedSubject"] != DBNull.Value ? reader["SpecializedSubject"].ToString() : "",
                            OptionalSubject = reader["OptionalSubject"] != DBNull.Value ? reader["OptionalSubject"].ToString() : ""
                        };
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving admission: " + ex.Message);
            }
        }

        public bool UpdateAdmissionStatus(int admissionID, string status, string remarks, int approvedBy)
        {
            try
            {
                using (SqlConnection connection = _dbConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE Admission SET AdmissionStatus = @Status, Remarks = @Remarks, 
                                    ApprovedBy = @ApprovedBy, ApprovalDate = @ApprovalDate WHERE AdmissionID = @AdmissionID";
                    
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Remarks", remarks ?? "");
                    cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy);
                    cmd.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@AdmissionID", admissionID);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating admission status: " + ex.Message);
            }
        }
    }
}

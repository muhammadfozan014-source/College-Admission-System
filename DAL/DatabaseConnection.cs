using System;
using System.Data.SqlClient;
using System.Configuration;

namespace ITMCollege.DAL
{
    public class DatabaseConnection
    {
        private static string _connectionString;

        public DatabaseConnection()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["CollegeAdmissionDB"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["CollegeAdmissionDB"].ConnectionString;
        }
    }
}

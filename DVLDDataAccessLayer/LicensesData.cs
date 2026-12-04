using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class LicensesData
    {
        public static int CreateLisences(
                                        int ApplicationID
                                       ,int  DriverID
                                       ,int  LicenseClassID
                                       ,int  CreatedByUserID
                                       ,DateTime IssueDate
                                       ,DateTime ExpirationDate
                                       ,string  Notes
                                       ,decimal  PaidFees
                                       ,bool isActive
                                       ,byte IssueReason) {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString)) {
                string query = $@"INSERT INTO Licenses
                                       (ApplicationID
                                       ,DriverID
                                       ,LicenseClassID
                                       ,CreatedByUserID
                                       ,IssueDate
                                       ,ExpirationDate
                                       ,Notes
                                       ,PaidFees
                                       ,isActive
                                       ,IssueReason)
                                 VALUES
                                       (@ApplicationID
                                       ,@DriverID
                                       ,@LicenseClassID
                                       ,@CreatedByUserID
                                       ,@IssueDate
                                       ,@ExpirationDate
                                       ,@Notes
                                       ,@PaidFees
                                       ,@isActive
                                       ,@IssueReason);
                                 SELECT SCOPE_IDENTITY();" ;

                using (SqlCommand command = new SqlCommand(query , conn)) {
                    try
                    {
                        conn.Open();

                        command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        command.Parameters.AddWithValue("@DriverID", DriverID);
                        command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        command.Parameters.AddWithValue("@IssueDate", IssueDate);
                        command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        if (String.IsNullOrEmpty(Notes))
                        {
                            command.Parameters.AddWithValue("@Notes", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Notes", Notes);
                        }
                        command.Parameters.AddWithValue("@PaidFees", PaidFees);
                        command.Parameters.AddWithValue("@isActive", isActive);
                        command.Parameters.AddWithValue("@IssueReason", IssueReason);

                        object value = command.ExecuteScalar();
                        return (value != null) ? Convert.ToInt32(value) : -1;
                    }
                    catch (Exception ex) { 
                        return -1;
                    }
                    
                    }   
            }
        }

        public static bool UpdateLicenese(
                                        int LicenseID
                                       , int ApplicationID
                                       , int DriverID
                                       , int LicenseClassID
                                       , int CreatedByUserID
                                       , DateTime IssueDate
                                       , DateTime ExpirationDate
                                       , string Notes
                                       , decimal PaidFees
                                       , bool isActive
                                       , byte IssueReason)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString))
            {
                string query = $@"UPDATE Licenses
                                  SET ApplicationID = @ApplicationID
                                     ,DriverID = @DriverID
                                     ,LicenseClassID = @LicenseClassID
                                     ,CreatedByUserID = @CreatedByUserID
                                     ,IssueDate = @IssueDate
                                     ,ExpirationDate = @ExpirationDate
                                     ,Notes = @Notes
                                     ,PaidFees = @PaidFees
                                     ,isActive = @isActive
                                     ,IssueReason = @IssueReason
                                WHERE LicenseID = @LicenseID";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();

                        command.Parameters.AddWithValue("@LicenseID", LicenseID);
                        command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                        command.Parameters.AddWithValue("@DriverID", DriverID);
                        command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                        command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                        command.Parameters.AddWithValue("@IssueDate", IssueDate);
                        command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
                        if (String.IsNullOrEmpty(Notes))
                        {
                            command.Parameters.AddWithValue("@Notes", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@Notes", Notes);
                        }
                        command.Parameters.AddWithValue("@PaidFees", PaidFees);
                        command.Parameters.AddWithValue("@isActive", isActive);
                        command.Parameters.AddWithValue("@IssueReason", IssueReason);

                        int effected = command.ExecuteNonQuery();
                        return (effected > 0) ;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }
            }
        }

        public static bool GetLicenseByID(int LicenseID
                                       , ref int ApplicationID
                                       , ref int DriverID
                                       , ref int LicenseClassID
                                       , ref int CreatedByUserID
                                       , ref DateTime IssueDate
                                       , ref DateTime ExpirationDate
                                       , ref string Notes
                                       , ref decimal PaidFees
                                       , ref bool isActive
                                       , ref byte IssueReason)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString)) {
                string query = $@"SELECT * FROM Licenses
                                 WHERE LicenseID = @LicenseID";
                using (SqlCommand command = new SqlCommand(query , conn)) {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                ApplicationID = (int)reader["ApplicationID"];
                                DriverID = (int)reader["DriverID"];
                                LicenseClassID = (int)reader["LicenseClassID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IssueDate = (DateTime)reader["IssueDate"];
                                ExpirationDate = (DateTime)reader["ExpirationDate"];
                                Notes = reader["Notes"].ToString();
                                PaidFees = (decimal)reader["PaidFees"];
                                isActive = (bool)reader["isActive"];
                                IssueReason = (byte)reader["IssueReason"];
                                return true;
                            }
                            else
                                return false;
                        }
                    }
                    catch (Exception ex) { 
                        return false;
                    }
                
                }

            }
        }

        public static bool GetLicenseByApplicationID(
                                        int ApplicationID
                                       , ref int LicenseID
                                       , ref int DriverID
                                       , ref int LicenseClassID
                                       , ref int CreatedByUserID
                                       , ref DateTime IssueDate
                                       , ref DateTime ExpirationDate
                                       , ref string Notes
                                       , ref decimal PaidFees
                                       , ref bool isActive
                                       , ref byte IssueReason)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString))
            {
                string query = $@"SELECT * FROM Licenses
                                 WHERE ApplicationID = @ApplicationID";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                LicenseID = (int)reader["LicenseID"];
                                DriverID = (int)reader["DriverID"];
                                LicenseClassID = (int)reader["LicenseClassID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IssueDate = (DateTime)reader["IssueDate"];
                                ExpirationDate = (DateTime)reader["ExpirationDate"];
                                Notes = reader["Notes"].ToString();
                                PaidFees = (decimal)reader["PaidFees"];
                                isActive = (bool)reader["isActive"];
                                IssueReason = (byte)reader["IssueReason"];
                                return true;
                            }
                            else
                                return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }

            }
        }

        public static bool GetLicenseByLocalDrivingLicenseApplicationID(
                                        int ApplicationID
                                       , ref int LicenseID
                                       , ref int DriverID
                                       , ref int LicenseClassID
                                       , ref int CreatedByUserID
                                       , ref DateTime IssueDate
                                       , ref DateTime ExpirationDate
                                       , ref string Notes
                                       , ref decimal PaidFees
                                       , ref bool isActive
                                       , ref byte IssueReason)
        {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString))
            {
                string query = $@"SELECT * FROM Licenses
                                 INNER JOIN  LocalDrivingLicenseApplications 
                                 ON LocalDrivingLicenseApplications.ApplicationID = Licenses.ApplicationID
                                 WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @ApplicationID ";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                LicenseID = (int)reader["LicenseID"];
                                DriverID = (int)reader["DriverID"];
                                LicenseClassID = (int)reader["LicenseClassID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                IssueDate = (DateTime)reader["IssueDate"];
                                ExpirationDate = (DateTime)reader["ExpirationDate"];
                                Notes = reader["Notes"].ToString();
                                PaidFees = (decimal)reader["PaidFees"];
                                isActive = (bool)reader["isActive"];
                                IssueReason = (byte)reader["IssueReason"];
                                return true;
                            }
                            else
                                return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }

            }
        }


        public static bool IsInternationalLicenseExistByLocalLicenseID(int LicenseID) {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString)) {
                string query = $@"SELECT FOUND = 1 FROM Licenses
                                INNER JOIN Applications
                                ON Applications.ApplicationID = Licenses.ApplicationID
                                WHERE Licenses.DriverID = (
                                SELECT DriverID FROM Licenses 
                                WHERE LicenseID = @LicenseID
                                ) AND Applications.ApplicationTypeID   =  6";
                using (SqlCommand command = new SqlCommand(query , conn)) {
                    command.Parameters.AddWithValue("@LicenseID", LicenseID);
                    try {
                        conn.Open();
                        object value = command.ExecuteScalar();
                        return (value != null) ? Convert.ToInt32(value) == 1 : false ;
                    } catch (Exception ex) { return false; }
                }
            }
        }


    }
}

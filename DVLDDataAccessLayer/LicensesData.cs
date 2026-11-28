using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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
                                       ,int IssueReason) {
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

    }
}

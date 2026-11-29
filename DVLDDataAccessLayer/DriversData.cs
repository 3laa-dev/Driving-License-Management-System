using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDDataAccessLayer
{
    public class DriversData
    {
        public static DataTable GetAllDrivers() {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString))
            {
                string query = $@"SELECT Drivers.DriverID ,Drivers.PersonID  ,People.NationalNo ,People.FirstName +' '+ People.LastName AS FullName ,Drivers.CreatedDate ,
                                    COUNT(CASE WHEN Licenses.isActive = 1 THEN 1 END) AS ActiveLicenses
                                    FROM Drivers 
                                    INNER JOIN People 
                                    ON People.PersonID = Drivers.PersonID
                                    RIGHT JOIN Licenses 
                                    ON Licenses.DriverID = Drivers.DriverID
                                    GROUP BY  Drivers.DriverID ,Drivers.PersonID  ,People.NationalNo ,People.FirstName +' '+People.LastName ,Drivers.CreatedDate";
                
                using (SqlCommand command = new SqlCommand(query , conn)) {
                    try
                    {
                        conn.Open();
                        DataTable Drivers = new DataTable();
                        using (SqlDataReader reader = command.ExecuteReader()) {
                            if (reader.HasRows) {
                                Drivers.Load(reader);
                            }
                            return Drivers;
                        }
                    }
                    catch (Exception ex) {
                        return null;
                    }
                }
            }
            
        }

        public static bool GetDriverByID(
            int DriverID , ref int PersonID , ref int CreatedByUserID , ref DateTime CreatedDate
            ) {

            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString)) {
                string query = $@"SELECT * FROM Drivers 
                                  WHERE DriverID = @DriverID";

                using (SqlCommand sqlCommand = new SqlCommand(query , conn)) {
                    
                    try {
                        conn.Open();
                        sqlCommand.Parameters.AddWithValue("@DriverID", DriverID);
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            if (reader.Read()) {
                                PersonID = (int)reader["PersonID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                CreatedDate = (DateTime)reader["CreatedDate"];
                                return true;
                            }
                            return false;
                        }
                    }catch (Exception ex) { return false; }
                }
            }

        }

        public static bool GetDriverByPersonID(int PersonID ,ref int DriverID , ref int CreatedByUserID, ref DateTime CreatedDate) {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString))
            {
                string query = $@"SELECT * FROM Drivers 
                                  WHERE PersonID = @PersonID";

                using (SqlCommand sqlCommand = new SqlCommand(query, conn))
                {

                    try
                    {
                        conn.Open();
                        sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DriverID = (int)reader["DriverID"];
                                CreatedByUserID = (int)reader["CreatedByUserID"];
                                CreatedDate = (DateTime)reader["CreatedDate"];
                                return true;
                            }
                            return false;
                        }
                    }
                    catch (Exception ex) { return false; }
                }
            }
        }

        public static int CreateDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate) {
            using (SqlConnection conn = new SqlConnection(DatabaseSettings.ConnectionString)) {
                string query = $@"INSERT INTO Drivers
                                		 (PersonID,CreatedByUserID,CreatedDate)
                                     VALUES 
                                		 ( @PersonID , @CreatedByUserID ,  @CreatedDate);
                                SELECT SCOPE_IDENTITY();";
                using (SqlCommand command = new SqlCommand(query , conn))
                {
                    command.Parameters.AddWithValue("@PersonID" , PersonID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
                    command.Parameters.AddWithValue("@CreatedDate", CreatedDate);
                    try
                    {
                        conn.Open();
                        object value = command.ExecuteScalar();
                        return (value != null) ? Convert.ToInt32(value) : -1;
                    }
                    catch (Exception ex) { return -1; }
                }
            }
        }
    }   
}

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsApplicationsDataAccess
    {
        
        public static bool DeleteApplication(int ApplicationID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            ;
            string query = "Delete From Applications Where ApplicationID = @ApplicationID";

            int RowsAffected = 0;

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) {
                clsDataAccessSetting.LogException(ex);
                RowsAffected = 0; }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool FindApplicationByID(int ApplicationID, ref int ApplicationPersonID, ref DateTime ApplicationDate,
           ref int ApplicationTypeID, ref int ApplicationStatus, ref DateTime LastStatusTime, ref float PaidFees, ref int CreatedByUserID)
        {
            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From Applications where ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicationPersonID = (int)reader["ApplicationPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusTime = (DateTime)reader["LastStatusDate"];
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsFound = true;
                }
                else
                    IsFound = false;

            }
            catch (Exception ex) {
                clsDataAccessSetting.LogException(ex);

                IsFound = false; }
            finally { connection.Close(); } 
            return IsFound;
        }


        public static bool UpdateApplication (int ApplicationID,int ApplicationPersonID, DateTime ApplicationDate,
            int ApplicationTypeID, int ApplicationStatus, DateTime LastStatusTime, float PaidFees, int CreatedByUserID)
        {
            int RowsAffected;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Update Applications Set 
            ApplicationPersonID = @ApplicationPersonID,
            ApplicationDate=@ApplicationDate
            ,ApplicationTypeID = @ApplicationTypeID,
             ApplicationStatus=@ApplicationStatus,
             LastStatusDate=@LastStatusDate,
             PaidFees=@PaidFees,
             CreatedByUserID=@CreatedByUserID
             Where ApplicationID = @ApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationPersonID", ApplicationPersonID);
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusTime);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                RowsAffected = 0; }
            finally { connection.Close(); }
            return RowsAffected > 0;


        }
        public static int AddNewApplication(int ApplicationPersonID,DateTime ApplicationDate,
            int ApplicationTypeID,int ApplicationStatus,DateTime LastStatusTime,float PaidFees,int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            int ApplicationID = -1;
            string query = @"Insert Into Applications(ApplicationPersonID,ApplicationDate,ApplicationTypeID
                           ,ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID)
                          Values(@ApplicationPersonID,@ApplicationDate,@ApplicationTypeID,
                          @ApplicationStatus,@LastStatusDate,
                          @PaidFees,@CreatedByUserID)
                          Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationPersonID", ApplicationPersonID);
            command.Parameters.AddWithValue("@ApplicationDate",ApplicationDate);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus",ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate",LastStatusTime);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID",CreatedByUserID);

            try
            {
                connection.Open();

                object result =command.ExecuteScalar();

                if (result != null&&int.TryParse(result.ToString(),out int insertedID)) {
                ApplicationID = insertedID; 
                }

            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return ApplicationID;

        }
    }
}

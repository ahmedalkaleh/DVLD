using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLocalDrivingLicenseApplicationsDataAccess
    {
        public static bool IsLocalDrivingLicenseApplicationFound(int PersonID, int LicenseClassID, int ApplicationStatus)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT Found=1
FROM     LocalDrivingLicenseApplications INNER JOIN
                  Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID INNER JOIN
                  People ON Applications.ApplicationPersonID = People.PersonID
				  WHERE PersonID=@PersonID And LicenseClassID=@LicenseClassID And ApplicationStatus = @ApplicationStatus";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);

            bool IsFound;

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                    IsFound = true;
                else
                    IsFound = false;

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally { connection.Close(); }
            return IsFound;
        }
        public static DataTable GetAllApplications()
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            DataTable dataTable = new DataTable();
            string query = @"Select * From LocalDrivingLicenseApplications_View order by ApplicationDate desc";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                dataTable.Load(reader);

            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }

            return dataTable;

        }
        public static bool FindLocalDrivingLicenseApplicationByID(int LocalDrivingLicenseApplicationID,ref int ApplicationID,ref int LicenseClassID)
        {
            SqlConnection connection=new SqlConnection(clsDataAccessSetting.ConnectionString);
            string query = @"Select * From LocalDrivingLicenseApplications 
                      Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand command  = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            bool IsFound = false;
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                } else IsFound = false;

            }catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally { connection.Close(); }
            return IsFound;
        }
        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,int ApplicationID, int LicenseClassID)
        {
            SqlConnection connection = new SqlConnection (clsDataAccessSetting.ConnectionString);
            string query = @"Update LocalDrivingLicenseApplications Set 
                            ApplicationID=@ApplicationID
                            , LicenseClassID = @LicenseClassID 
                            Where LocalDrivingLicenseApplicationID= @LocalDrivingLicenseApplicationID";

            int RowsAffected = 0;
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                RowsAffected = 0; }
            finally { connection.Close(); }
            return RowsAffected > 0;

        }
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            ;
            string query = "Delete From LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";

            int RowsAffected = 0;

            SqlCommand command= new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();

            }catch(Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                RowsAffected = 0; }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static int AddNewLocalDrivingLicenseApplication(int ApplicationID,int LicenseClassID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            int LocalDrivingLicenseApplicationID = -1;
            string query = @"Insert Into LocalDrivingLicenseApplications (ApplicationID,LicenseClassID) Values 
                                (@ApplicationID,@LicenseClassID)
                             Select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID",ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID",LicenseClassID);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                    LocalDrivingLicenseApplicationID = InsertedID;

            }catch(Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return LocalDrivingLicenseApplicationID;

        }
         
    }
}

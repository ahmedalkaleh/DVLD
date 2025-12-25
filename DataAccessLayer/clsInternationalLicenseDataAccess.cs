using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsInternationalLicenseDataAccess
    {
        public static DataTable GetInternationalLicensesForDriverID(int DriverID)
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT InternationalLicenseID, ApplicationID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID
FROM     InternationalLicenses
				  Where DriverID = @DriverID;"
;
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return table;
        }

        public static DataTable GetInternationalLicenses()
        {
            DataTable table = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT InternationalLicenseID, ApplicationID, DriverID ,IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID
FROM     InternationalLicenses
				  "
;
            SqlCommand command = new SqlCommand(query, connection);

            

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return table;
        }

        public static bool FindInternationalLicenseByLicenseID(int IssuedUsingLicenseID,  ref int InternationalLicenseID, ref int DriverID,
            ref  int ApplicationID ,ref DateTime IssueDate, ref DateTime ExpirationDate,
             ref bool IsActive,
            ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From InternationalLicenses Where IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    InternationalLicenseID = (int)reader["InternationalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];


                    IsActive = (bool)reader["IsActive"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }

            finally { connection.Close(); }
            return IsFound;
        }



        public static bool FindLicense(int InternationalLicenseID, ref int ApplicationID, ref int DriverID,
            ref int IssuedUsingLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate,
             ref bool IsActive,
            ref int CreatedByUserID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From InternationalLicenses Where InternationalLicenseID = @InternationalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssuedUsingLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                   
                    
                    IsActive = (bool)reader["IsActive"];
                    
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }

            finally { connection.Close(); }
            return IsFound;
        }
        public static DataTable GetAllApplications()
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            DataTable dataTable = new DataTable();
            string query = @"SELECT  InternationalLicenseID as 'Int.LicenseID', ApplicationID, DriverID, IssuedUsingLocalLicenseID as 'L.LicenseID', IssueDate, ExpirationDate, IsActive
FROM     InternationalLicenses order by InternationalLicenseID desc";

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
        public static bool UpdateLicense(int InternationalLicenseID, int ApplicationID, int DriverID,
            int IssuedUsingLicenseID, DateTime IssueDate, DateTime ExpirationDate,
             bool IsActive,
            int CreatedByUserID)
        {
            int RowsEffected = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Update License Set ApplicationID = @ApplicationID
                           ,DriverID = @DriverID,IssuedUsingLicenseID = @IssuedUsingLocalLicenseID,IssueDate = @IssueDate
                              ExpirationDate =@ExpirationDate,IsActive = @IsActive
                             CreatedByUserID = @CreatedByUserID
                             Where InternationalLicenseID = @InternationalLicenseID";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLicenseID", IssuedUsingLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
           
            command.Parameters.AddWithValue("@IsActive", IsActive);
           
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                RowsEffected = command.ExecuteNonQuery();


            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return RowsEffected > 0;
        }
        public static int AddNewLicense(int ApplicationID, int DriverID,
            int IssuedUsingLicenseID, DateTime IssueDate, DateTime ExpirationDate,
             bool IsActive, 
            int CreatedByUserID)
        {
            int InternationalLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Insert Into InternationalLicenses (ApplicationID,DriverID,IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID) Values
                           (@ApplicationID,@DriverID,@IssuedUsingLocalLicenseID,@IssueDate,@ExpirationDate,
                             @IsActive,@CreatedByUserID)
                            Select SCOPE_IDENTITY()";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
           
            command.Parameters.AddWithValue("@IsActive", IsActive);
            
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    InternationalLicenseID = InsertedID;
                }

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }
            finally { connection.Close(); }
            return InternationalLicenseID;

        }
    }
}

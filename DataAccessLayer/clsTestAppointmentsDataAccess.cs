using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public  class clsTestAppointmentsDataAccess
    {
        public static bool FindAppointment (int TestAppointmentID,ref int TestTypeID,ref int LocalDrivingLicenseApplicationID,
            ref DateTime AppointmentDate,ref int CreatedByUserID,ref float PaidFees,ref bool IsLocked)
        {
            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From TestAppointments where TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID",TestAppointmentID);
            

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];
                    IsFound = true;
                }
                else
                    IsFound = false;

            }catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally { connection.Close(); }
            return IsFound;

        }
        public static bool UpdateAppointment(int TestAppointmentID ,int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
                      float PaidFees, int CreatedByUserID, bool IsLocked)
        {
            int RowsEffected; 
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string query = @"Update TestAppointments 
                            set TestTypeID = @TestTypeID,
                           LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                           AppointmentDate = @AppointmentDate,
                           PaidFees = @PaidFees,
                           CreatedByUserID = @CreatedByUserID,
                           IsLocked = @IsLocked
                           Where TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);    
            
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);

            try {
                connection.Open();
                RowsEffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                RowsEffected = 0; }
            finally { connection.Close(); }
            return RowsEffected > 0;


            }
        
        public static int AddNewAppointment(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate,
                      float PaidFees, int CreatedByUserID, bool IsLocked)
        {
            int TestAppointmentID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Insert into TestAppointments (TestTypeID,LocalDrivingLicenseApplicationID,
                           AppointmentDate,PaidFees,CreatedByUserID,IsLocked) Values (@TestTypeID,@LocalDrivingLicenseApplicationID,
                           @AppointmentDate,@PaidFees,@CreatedByUserID,@IsLocked);
                           Select SCOPE_IDENTITY();
                             ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    TestAppointmentID = insertedID;
                
            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }
            finally { connection.Close(); }
            return TestAppointmentID;
        }


        public static DataTable GetAppointmentsForAppIDAndTypeID(int LocalDrivingLicenseApplicationID, int TypeID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"select TestAppointments.TestAppointmentID,TestAppointments.AppointmentDate,
         TestAppointments.PaidFees,TestAppointments.IsLocked
         from TestAppointments
         where TestTypeID = @TestTypeID and LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
           Order By TestAppointmentID Desc
";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    dt.Load(reader);
                
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return dt;
      
        }



    }
}

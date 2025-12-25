using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsTestsDataAccess
    {
        public static int AddNewTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int TestID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Insert Into Tests (TestAppointmentID,TestResult,Notes,CreatedByUserID) Values 
                                               (@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
                             Update TestAppointments SET IsLocked = 1 where TestAppointmentID =@TestAppointmentID; 
                            Select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    TestID = InsertedID;
                }
                else
                    TestID = -1;

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                TestID = -1; }
            finally { connection.Close(); }
            return TestID;
        }
        public static int FindFailedTrails(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            int Trail;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string query = @"SELECT COUNT(TestAppointments.TestTypeID) AS Trails
FROM     TestAppointments INNER JOIN
                  Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID INNER JOIN
                  TestTypes ON TestAppointments.TestTypeID = TestTypes.TestTypeID
				  where TestResult=0and LocalDrivingLicenseApplicationID= @LocalDrivingLicenseApplicationID and TestTypes.TestTypeID = @TestTypeID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Trail = (int)reader["Trails"];
                }
                else
                    Trail = -1;

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                Trail = -1; }
            finally { connection.Close(); }
            return Trail;
        }

        public static bool FindLastPassedTestByldlAppID(int appID,ref int TestID,
            ref int TestAppointmentID,ref string Notes,ref int CreatedByUserID,ref int TestTypeID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT Top 1 Tests.*, TestTypes.TestTypeID
FROM     Tests INNER JOIN
                  TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID INNER JOIN
                  TestTypes ON TestAppointments.TestTypeID = TestTypes.TestTypeID
				  Where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID And TestResult=1
				  order by TestID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", appID);

            bool IsFound;

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    if (reader["Notes"]!=DBNull.Value)
                    Notes = (string)reader["Notes"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    TestTypeID = (int)reader["TestTypeID"];
                } else IsFound = false;

            }catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally { connection.Close(); }
            return IsFound;
        }

    }
}

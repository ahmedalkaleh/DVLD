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
    public class clsDriversDataAccess
    {
        public static int AddNewDriver(int PersonID,int CreatedByUserID,DateTime CreatedDate) {
            int DriverID =-1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Insert Into Drivers (PersonID,CreatedByUserID,CreatedDate) Values (@PersonID,@CreatedByUserID,@CreatedDate)
                             Select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID",CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate",CreatedDate);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null&&int.TryParse(Result.ToString(),out int InsertedID))
                {
                    DriverID = InsertedID;
                }
                

            }catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); } 
            return DriverID;




        }


        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * From Drivers_View";

            SqlCommand command = new SqlCommand(query, connection); 

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool FindDriverByPersonID(int PersonID,ref int DriverID,ref int CreatedByUserID,ref DateTime CreatedDate)
        {
            bool IsFound = false ;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from Drivers Where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
                


            }
            catch (Exception ex) {

                clsDataAccessSetting.LogException(ex);

            }
            finally
            {
                connection.Close();
            }
            return IsFound;
            
        }

        public static bool FindDriverByDriverID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from Drivers Where DriverID = @DriverID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }



            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally
            {
                connection.Close();
            }
            return IsFound;

        }
    }
}

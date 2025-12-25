using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsUserDataAccess
    {
        
        public static bool UpdateUser(int UserID, string UserName,
            string Password,bool IsActive)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SP_UpdateUser";
            SqlCommand command = new SqlCommand(query, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }

        
        public static bool DeleteUser(int UserID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            int RowsAffected = 0;

            string query = @"SP_DeleteUser";

            

            SqlCommand command = new SqlCommand(query, connection);

            command.CommandType= CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }
            finally {
                connection.Close();
            }
            return RowsAffected > 0;

        }
        public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            
            using (SqlCommand cmd = new SqlCommand("CreateUser", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersonID", PersonID);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Direction = ParameterDirection.Output;

                connection.Open();
                cmd.ExecuteNonQuery();
                UserID = (int)cmd.Parameters["@UserID"].Value;
            }
            connection.Close();
            return UserID;

        }
        public static bool GetUserInfoByUserID(int UserID,ref string UserName,
            ref string Password,ref int PersonID,ref bool IsActive)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString)
                ;

            string query = "Select * From Users Where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader;
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];
                    IsFound = true;
                }
                else
                    IsFound = false;
            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }
            finally { connection.Close(); }
            return IsFound;
    


        }

        public static bool IsPersonIDExist(int PersonID)
        {
            bool IsFound;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select Found = 1 From Users Where PersonID = @PersonID ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID",PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;

                reader.Close();

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }
        public static bool IsUserNameExist(string userName)
        {
            bool IsFound;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select Found = 1 From Users Where UserName = @UserName ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", userName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;

                reader.Close();

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }

            finally 
            {
                connection.Close(); 
            }

            return IsFound;
            
        }

        public static DataTable GetAllUsers()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT Users.UserID, Users.PersonID,FullName = People.FirstName + ' ' + People.SecondName + ' ' + People.LastName, Users.UserName,Users.IsActive
FROM     Users INNER JOIN
                  People ON Users.PersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                dt.Load(reader);


            }
            catch(Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
            }

            finally { connection.Close(); }

            return dt;

        }
        public static bool GetUserInfoByUserNameAndPassword( ref int UserID,string UserName,string Password,ref int PersonID,ref bool IsActive)
        {

            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From Users Where UserName = @UserName and Password = @Password";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    IsActive = (bool)reader["IsActive"];
                }
                else
                {
                    IsFound = false;
                }
            }catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally { connection.Close(); }
            return IsFound;

        }

          


    }
}

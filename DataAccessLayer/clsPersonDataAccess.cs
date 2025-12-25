using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Globalization;
using System.Diagnostics.Eventing.Reader;


namespace DataAccessLayer
{
    public class clsPersonDataAccess
    {

        public static DataTable GetAllCanApplicatePeople()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCanApplicatePeople", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader != null)
                    {
                        dt.Load(reader);
                    }

                }

                return dt;
            }
        }

            public static DataTable GetAllNotUsersPeople()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnectionString)) {
                using (SqlCommand command = new SqlCommand("SP_GetNotUsersPeople", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader != null)
                    {
                        dt.Load(reader);
                    }

                }

                return dt;
        }
            
            
        }

        public static bool IsPersonExist(string NatoinalNo)
        {
            bool IsFound;

            SqlConnection connection =new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select Found = 1 From People Where NationalNo = @NationalNo";


            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@NationalNo", NatoinalNo);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.Read();

                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }

            finally { connection.Close(); }

            return IsFound;
        }

        public static bool GetPersonInfoByID(int PersonID,ref string FirstName, ref string SecondName
            , ref string ThirdName, ref string LastName, ref string NationalNo, ref DateTime DateOfBirth
            , ref short Gender, ref string Phone, ref string Email, ref string Address,
            ref int NationalityCountryID, ref string ImagePath)
        {

            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From People Where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Email = (string)reader["Email"];
                    NationalNo = (string)reader["NationalNo"];
                    Address = (string)reader["Address"];
                    Gender = (byte)reader["Gendor"];
                    Phone = (string)reader["Phone"];


                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = "";
                    }



                }
                else
                    IsFound = false;
                reader.Close();

            }
            catch(Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }
            finally { connection.Close(); }

            return IsFound;



        }


        public static bool GetPersonInfoByNationalNo(ref int PersonID, ref string FirstName, ref string SecondName
            , ref string ThirdName, ref string LastName,  string NationalNo, ref DateTime DateOfBirth
            , ref short Gender, ref string Phone, ref string Email, ref string Address,
            ref int NationalityCountryID, ref string ImagePath)
        {

            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From People Where NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo",NationalNo);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    IsFound = true;

                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Email = (string)reader["Email"];
                    PersonID  = (int)reader["PersonID"];
                    Address = (string)reader["Address"];
                    Gender = (byte)reader["Gendor"];
                    Phone = (string)reader["Phone"];


                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        ImagePath = "";
                    }



                }
                else
                    IsFound = false;
                reader.Close();

            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }
            finally { connection.Close(); }

            return IsFound;



        }

        public static DataTable GetAllPeople()
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);
            string query = "SELECT People.PersonID, People.FirstName, People.LastName, Gender = \r\ncase \r\n When   People.Gendor='0' Then 'M'\r\n Else 'F'\r\n End\r\n,People.NationalNo, People.DateOfBirth, People.Address, Countries.CountryName, People.Phone, People.Email\r\nFROM     People INNER JOIN\r\n                  Countries ON People.NationalityCountryID = Countries.CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }

                reader.Close();


            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return dataTable;
        }

        public static int AddNewPerson(string FirstName ,string SecondName
            ,string ThirdName,string LastName,string NationalNo,DateTime DateOfBirth
            ,short Gender,string  Phone,string Email,string Address,
            int NationalityCountryID,string ImagePath)
        {
            int PersonID = -1;
            SqlConnection connection =new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"INSERT INTO People (NationalNo, FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
                             VALUES (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gender,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != "" && ImagePath != null)
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            { 
                
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID)) 
                PersonID = insertedID;
                


            }
            catch(Exception ex) 
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally
            { 
                connection.Close();
            }
            
            return PersonID;


        }


        public static bool DeletePerson(int PersonID)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            int RowsAffected = 0;

            string query = "Delete People Where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);


            try
            {

                connection.Open();

                RowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally 
            { 
                connection.Close();
            }

            return RowsAffected > 0;


        }
        public static bool UpdatePerson(int PersonID,string FirstName, string SecondName
            , string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth
            , short Gender , string Phone, string Email, string Address,
            int NationalityCountryID, string ImagePath)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"
        UPDATE People
         SET NationalNo = @NationalNo
           ,FirstName = @FirstName
           ,SecondName = @SecondName
           ,ThirdName = @ThirdName
           ,LastName = @LastName
           ,DateOfBirth = @DateOfBirth
           ,Gendor = @Gender
           ,Address = @Address
           ,Phone = @Phone
           ,Email = @Email
           ,NationalityCountryID = @NationalityCountryID
           ,ImagePath = @ImagePath
            WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if (ImagePath != "" && ImagePath != null)
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                connection.Open();
                rowsAffected= command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally 
            {
                connection.Close(); 
            }

            return (rowsAffected > 0);

        }


    }
}

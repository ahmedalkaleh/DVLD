using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;


using System.Data.SqlClient;
namespace DataAccessLayer
{
    public  class clsCountryDataAccess
    {


        public static bool GetCountryInfoByName(string CountryName ,ref int ID)
        {

            bool IsFound;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From Countries Where CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ID = (int)reader["CountryID"];

                    IsFound = true;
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

        public static bool GetCountryInfoByID(ref string CountryName , int CountryID)
        {
            bool IsFound;

            SqlConnection connection = new SqlConnection( clsDataAccessSetting.ConnectionString);

            string query = "Select * From Countries Where CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

             try
            {

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    CountryName = (string)reader["CountryName"];
                    IsFound = true;
                }
                else
                    IsFound = false;

            }
            catch(Exception ex) 
            {
                clsDataAccessSetting.LogException(ex);

                IsFound = false;
            }
            finally { connection.Close(); }
            return IsFound;

        } 
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From Countries Order by Countries.CountryName ";

            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();

                SqlDataReader reader= command.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);
                reader.Close();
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


    }
}

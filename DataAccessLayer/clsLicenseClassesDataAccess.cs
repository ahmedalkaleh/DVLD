using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsLicenseClassesDataAccess
    {
        public static DataTable GetPossibleLicenseClasses(int PersonID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetLicenseClassesPossible", conn))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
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
            
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From LicenseClasses ";

            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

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
        public static bool Find(int LicenseClassID, ref string LicenseName, ref string ClassDescription, ref
            int MinimumAllowedAge, ref int DefaultValidityLength, ref float classFees)
        {
            bool IsFound;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From LicenseClasses Where LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    LicenseName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    classFees = Convert.ToSingle(reader["ClassFees"]);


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

        public static bool FindByLicenseName(ref int  LicenseClassID, string LicenseName, ref string ClassDescription, ref
            int MinimumAllowedAge, ref int DefaultValidityLength, ref float classFees)
        {
            bool IsFound;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * From LicenseClasses Where ClassName = @ClassName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClassName", LicenseName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;

                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    classFees = Convert.ToSingle(reader["ClassFees"]);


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

    }
}

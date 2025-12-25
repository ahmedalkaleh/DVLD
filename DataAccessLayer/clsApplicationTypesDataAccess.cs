using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsApplicationTypesDataAccess
    {
        public static bool UpdateApplicationType(int ID,string Title ,float Fees)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Update ApplicationTypes 
   SET ApplicationTypeTitle = @ApplicationTypeTitle,
       ApplicationFees = @ApplicationFees
    Where ApplicationTypeID = @ApplicationTypeID    ";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeTitle ", Title);
            command.Parameters.AddWithValue("@ApplicationFees", Fees);
            command.Parameters.AddWithValue("@ApplicationTypeID", ID);


            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();


            }catch (Exception ex)
            {

                clsDataAccessSetting.LogException(ex);

            }
            finally { connection.Close(); }
            return RowsAffected > 0;
        }
        public static bool FindApplicationByID(int ID, ref string Title, ref float Fees)
        {
            bool IsFound;
            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"select *
  FROM [DVLD].[dbo].[ApplicationTypes]
where ApplicationTypeID = @ApplicationTypeID
";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    Title = (string)reader["ApplicationTypeTitle"];
                    Fees = Convert.ToSingle(reader["ApplicationFees"]);


                }
                else
                    IsFound = false;
            }
            catch (Exception ex)
            {
                clsDataAccessSetting.LogException(ex);
                IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }


        public static DataTable GetAllApplicationTypes()
        {

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"SELECT[ApplicationTypeID]
      ,[ApplicationTypeTitle]
      ,[ApplicationFees]
  FROM[DVLD].[dbo].[ApplicationTypes]";
            SqlCommand command = new SqlCommand(query, connection);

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

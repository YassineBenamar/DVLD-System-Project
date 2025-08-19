
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsAppTypesData
    {
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = "Select * from ApplicationTypes;";
            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);

                }
                reader.Close();
            }

            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
           return dt;
        }

        public static bool FindApplicationTypes(int AppTypeID, ref string AppTypeTitle,
            ref float Fees)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from ApplicationTypes 
                          where ApplicationTypeID=@ApplicationTypeID;";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", AppTypeID);
            

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    IsFound = true;

                    AppTypeTitle =(string)reader["ApplicationTypeTitle"];
                    Fees = Convert.ToSingle(reader["ApplicationFees"]);
                }
               
                reader.Close();
            }
            catch(Exception ex)
            {
                 IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static bool UpdateApplicationTypes(int AppTypesID,string AppTypeTitle,
            float AppTypesFees)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Update ApplicationTypes SET
                           ApplicationTypeTitle=@ApplicationTypeTitle,
                           ApplicationFees=@ApplicationFees
                           where ApplicationTypeID=@ApplicationTypeID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", AppTypesID);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", AppTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", AppTypesFees);
            

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
               
            }
            catch(Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
            return RowsAffected > 0;
        }
    }
}

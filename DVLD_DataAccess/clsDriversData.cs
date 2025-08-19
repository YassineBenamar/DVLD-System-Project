using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsDriversData
    {
        public static DataTable GetAllDrivers()

            {
                DataTable dt = new DataTable();
                SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
                string Query = @"SELECT * FROM Drivers_View;";
                SqlCommand command = new SqlCommand(Query, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    connection.Close();
                }
                return dt;
            }
        public static bool FindDriverByID(int DriverID,ref int PersonID, ref int UserID,
            ref DateTime DateCreation )
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = "select * from Drivers where DriverID=@DriverID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    UserID = (int)reader["CreatedByUserID"];
                    DateCreation = (DateTime)reader["CreatedDate"];
                }
                else
                {
                    IsFound = false;
                }

                reader.Close();
            }
            catch (Exception)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static bool FindDriverByPersonID(int PersonID, ref int DriverID,
            ref int UserID,ref DateTime DateCreation)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = "select * from Drivers where PersonID=@PersonID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    DriverID = (int)reader["DriverID"];
                    UserID = (int)reader["CreatedByUserID"];
                    DateCreation = (DateTime)reader["CreatedDate"];
                }
                else
                {
                    IsFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        public static int AddNewDriver(int PersonID,int UserID)

        {
            int DriverID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Insert Into Drivers (PersonID,CreatedByUserID,CreatedDate) values
                          (@PersonID,@CreatedByUserID,@CreatedDate);
                           select Scope_Identity();";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", UserID);
            command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    DriverID = InsertedID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return DriverID;
        }
        public static bool UpdateDriverInfo(int DriverID,int PersonID,int UserID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Update Drivers Set
                          PersonID=@PersonID,
                          CreatedByUserID=@CreatedByUserID,
                          
                          where DriverID=@DriverID;";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", UserID);

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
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

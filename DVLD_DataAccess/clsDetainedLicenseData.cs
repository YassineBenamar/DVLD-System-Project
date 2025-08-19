using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsDetainedLicenseData
    {
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from DetainedLicenses_View";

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
        public static bool FindDetainedLicenseByDetainID(int DetainID,ref int LicenseID,
            ref DateTime DetainDate,ref float FineFees,ref int CreatedUserID,ref bool IsReleased,
            ref DateTime ReleaseDate,ref int ReleasedUserID,ref int ReleaseAppID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from DetainedLicenses where DetainID=@DetainID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DetainID", DetainID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    LicenseID = (int)reader["LicenseID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = Convert.ToSingle(reader["FineFees"]);
                    CreatedUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == DBNull.Value)
                        ReleasedUserID = -1;
                    else
                        ReleasedUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == DBNull.Value)
                        ReleaseAppID = -1;
                    else
                        ReleaseAppID = (int)reader["ReleaseApplicationID"];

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
        public static bool FindDetainedLicenseByLicenseID(int LicenseID, ref int DetainID,
            ref DateTime DetainDate, ref float FineFees, ref int CreatedUserID, ref bool IsReleased,
            ref DateTime ReleaseDate, ref int ReleasedUserID, ref int ReleaseAppID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from DetainedLicenses where LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = Convert.ToSingle(reader["FineFees"]);
                    CreatedUserID = (int)reader["CreatedByUserID"];
                    IsReleased = (bool)reader["IsReleased"];

                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserID"] == DBNull.Value)
                        ReleasedUserID = -1;
                    else
                        ReleasedUserID = (int)reader["ReleasedByUserID"];

                    if (reader["ReleaseApplicationID"] == DBNull.Value)
                        ReleaseAppID = -1;
                    else
                        ReleaseAppID = (int)reader["ReleaseApplicationID"];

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
        public static int AddNewDetainedLicense(int LicenseID,
            DateTime DetainDate,float FineFees,int CreatedUserID)
        {
            int DetainedLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"INSERT INTO DetainedLicenses
           (LicenseID
           ,DetainDate
           ,FineFees
           ,CreatedByUserID
           ,IsReleased
            )
     VALUES
           (@LicenseID
           ,@DetainDate
           ,@FineFees
           ,@CreatedByUserID
           ,0
            );
            select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DetainDate", DetainDate);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DetainedLicenseID = insertedID;
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return DetainedLicenseID;
        }
        public static bool UpdateDetainedLicense(int DetainID,int LicenseID,
            DateTime DetainDate, float FineFees, int CreatedUserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"UPDATE DetainedLicenses
   SET LicenseID = @LicenseID
      ,DetainDate = @DetainDate
      ,FineFees = @FineFees
      ,CreatedByUserID = @CreatedByUserID
      where DetainID=@DetainID";

            SqlCommand command = new SqlCommand(Query,connection);
            command.Parameters.AddWithValue("@DetainID", DetainID);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DetainDate", DetainDate);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedUserID);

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
        public static bool ReleaseDetainedLicense(int DetainID, 
            int ReleasedUserID, int ReleaseAppID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"UPDATE DetainedLicenses
       SET IsReleased=1
      ,ReleaseDate = @ReleaseDate
      ,ReleasedByUserID = @ReleasedByUserID
      ,ReleaseApplicationID = @ReleaseApplicationID
       where DetainID=@DetainID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@DetainID", DetainID);
            command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseAppID);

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
        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsDetained = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select IsDetained=1 from DetainedLicenses where 
                           LicenseID=@LicenseID and IsReleased=0;";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if(result!=null)
                {
                    IsDetained = Convert.ToBoolean(result);
                }
                    
            }
            catch(Exception ex)
            {
                IsDetained = false;
            }
            finally
            {
                connection.Close();
            }
            return IsDetained;
        }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccess
{
    public class clsInternationalLicenseData
    {
        public static DataTable GetAllInternationLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query= @"select * from InternationalLicenses";
            SqlCommand command = new SqlCommand(Query, connection);
           
            try
            {
                connection.Open();
               SqlDataReader reader= command.ExecuteReader();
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
        public static bool FindInternationalLicenseWithInterID(int InterLicenseID,ref int AppID,
            ref int DriverID,ref int IssueLocalID,ref DateTime IssueDate,ref DateTime ExpDate,
            ref bool IsActive,ref int UserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from InternationalLicenses
                           where InternationalLicenseID=@InternationalLicenseID";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID",InterLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if(reader.Read())
                {
                    IsFound = true;
                    AppID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssueLocalID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    UserID = (int)reader["CreatedByUserID"];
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
        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"
                           select InternationalLicenseID,ApplicationID,IssuedUsingLocalLicenseID,
                           IssueDate,ExpirationDate,IsActive from InternationalLicenses
                           where DriverID=@DriverID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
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
        public static int AddNewInternationalLicense(int AppID,int DriverID,
            int issuedLocalID,DateTime IssueDate,DateTime ExpDate,bool IsActive,int UserID)
        {
            int InterLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"
            Update InternationalLicenses
            Set IsActive=0
            where DriverID=@DriverID;

           INSERT INTO InternationalLicenses
           (
            ApplicationID
           ,DriverID
           ,IssuedUsingLocalLicenseID
           ,IssueDate
           ,ExpirationDate
           ,IsActive
           ,CreatedByUserID
            )
            VALUES
           (
            @ApplicationID,
            @DriverID,
            @IssuedUsingLocalLicenseID,
            @IssueDate,
            @ExpirationDate,
            @IsActive,
            @CreatedByUserID
            ); SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@ApplicationID", AppID);
            command.Parameters.AddWithValue("@DriverID",DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", issuedLocalID);
            command.Parameters.AddWithValue("@IssueDate",IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate",ExpDate);
            command.Parameters.AddWithValue("@IsActive",IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID",UserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InterLicenseID = insertedID;
                }
            }
            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return InterLicenseID;
        }
        public static bool UpdateInternationalLicenseInfo(int InterLocalID,int AppID, int DriverID,
            int issuedLocalID, DateTime IssueDate, DateTime ExpDate, bool IsActive, int UserID)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"UPDATE InternationalLicenses
                            SET
                            ApplicationID = @ApplicationID,
                            DriverID = @DriverID,
                            IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
                            IssueDate = @IssueDate,
                            ExpirationDate = @ExpirationDate,
                            IsActive = @IsActive,
                            CreatedByUserID = @CreatedByUserID,

                            WHERE InternationalLicenseID=@InternationalLicenseID";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InterLocalID);
            command.Parameters.AddWithValue("@ApplicationID",AppID);
            command.Parameters.AddWithValue("@DriverID",DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID",issuedLocalID);
            command.Parameters.AddWithValue("@IssueDate",IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate",ExpDate);
            command.Parameters.AddWithValue("@IsActive",IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID", UserID);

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
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            int InterLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select InternationalLicenseID from InternationalLicenses where DriverID=@DriverID
                             and GETDATE() between IssueDate and ExpirationDate
                             Order by ExpirationDate Desc;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InterLicenseID = insertedID;
                }
            }

            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return InterLicenseID;
        }
    }
}

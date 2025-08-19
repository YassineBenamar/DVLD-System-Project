using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentsData
    {
        public static DataTable GetAllTestAppointments()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from TestAppointments_View";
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
        public static bool FindTestAppointmentByID(int AppointID,ref int TestType,
            ref int LocalDriveID, ref DateTime AppointDate, ref float Fees,
            ref int UserID,ref bool IsLocked,ref int RetakeTestApplicationID)
        {

            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Select * from TestAppointments  
                           where TestAppointmentID=@TestAppointmentID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", AppointID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestType= (int)reader["TestTypeID"];
                    LocalDriveID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointDate = (DateTime)reader["AppointmentDate"];
                    Fees = Convert.ToSingle(reader["PaidFees"]);
                    UserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];

                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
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
      
        public static DataTable GetTestAppointmentByTestType(int LocalDriveID,int TestTypeID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select TestAppointmentID,AppointmentDate,PaidFees,IsLocked
                          from TestAppointments 
                          where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and
                          TestTypeID=@TestTypeID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDriveID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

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
        public static int AddNewTestAppointment(int TestTypeID,
             int LocalDriveID, DateTime AppointDate, float Fees,
             int UserID,int RetakeTestApplicationID)
        {
            int TestAppointID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Insert Into TestAppointments
                           (TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,
                            PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID) 
                           values
                           (@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,
                           @PaidFees,@CreatedByUserID,0,@RetakeTestApplicationID);
                           select Scope_Identity();";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDriveID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointDate);
            command.Parameters.AddWithValue("@PaidFees", Fees);
            command.Parameters.AddWithValue("@CreatedByUserID", UserID);

            if (RetakeTestApplicationID !=-1)
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", System.DBNull.Value);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    TestAppointID = InsertedID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return TestAppointID;

        }
        public static bool UpdateTestAppointmentInfo(int AppointID,int TestTypeID,
             int LocalDriveID, DateTime AppointDate, float Fees,
             int UserID, bool IsLocked,int RetakeTestApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);

            string query = @"UPDATE TestAppointments
                          SET TestTypeID=@TestTypeID, 
                              LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                              AppointmentDate = @AppointmentDate,
                              PaidFees = @PaidFees,
                              CreatedByUserID = @CreatedByUserID,
                              IsLocked = @IsLocked,
                              RetakeTestApplicationID=@RetakeTestApplicationID
                              
                         WHERE TestAppointmentID=@TestAppointmentID";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@TestAppointmentID", AppointID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDriveID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointDate);
            command.Parameters.AddWithValue("@PaidFees", Fees);
            command.Parameters.AddWithValue("@CreatedByUserID", UserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);

            if (RetakeTestApplicationID != -1)
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static int GetTestID(int AppointID)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select TestID from Tests where TestAppointmentID=@TestAppointmentID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID",AppointID);

            try
            {
                connection.Open();
                
                object result = command.ExecuteScalar();

                if(result!=null && int.TryParse(result.ToString(),out int InsertedID))
                {
                    TestID = InsertedID;
                }
            }

            catch(Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return TestID;
        }


    }
}

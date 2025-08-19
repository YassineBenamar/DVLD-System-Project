using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsLicenseClassesData
    {
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"select * from LicenseClasses";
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
        public static bool FindLicenseClassByID(int ID, ref string Name, ref string Description,
           ref byte MinAge,ref byte Validity ,ref float Fees)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Select * from LicenseClasses  
                           where LicenseClassID=@LicenseClassID";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    Name = (string)reader["ClassName"];
                    Description = (string)reader["ClassDescription"];
                    MinAge = (byte)reader["MinimumAllowedAge"];
                    Validity = (byte)reader["DefaultValidityLength"];
                    Fees = Convert.ToSingle(reader["ClassFees"]);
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
        public static bool FindLicenseClassByName(string Name, ref int ID, ref string Description,
          ref byte MinAge, ref byte Validity, ref float Fees)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Select * from LicenseClasses  
                           where ClassName=@ClassName";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ClassName", Name);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    ID = (int)reader["LicenseClassID"];
                    Description = (string)reader["ClassDescription"];
                    MinAge = (byte)reader["MinimumAllowedAge"];
                    Validity = (byte)reader["DefaultValidityLength"];
                    Fees = Convert.ToSingle(reader["ClassFees"]);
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
        public static int AddNewLicenseClass(string Name, string Description,
            byte MinAge, byte Validity, float Fees)
        {
            int LicenseClassID = -1;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Insert Into LicenseClasses (ClassName,ClassDescription,
                           MinimumAllowedAge,DefaultValidityLength,ClassFees)
                           values
                           (@ClassName,@ClassDescription,@MinimumAllowedAge
                           ,@DefaultValidityLength,@ClassFees); 
              
                           select Scope_Identity();";
            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ClassName", Name);
            command.Parameters.AddWithValue("@ClassDescription", Description);
            command.Parameters.AddWithValue("@MinimumAllowedAge", MinAge);
            command.Parameters.AddWithValue("@DefaultValidityLength", Validity);
            command.Parameters.AddWithValue("@ClassFees",Fees);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    LicenseClassID = InsertedID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return LicenseClassID;
        }
        public static bool UpdateLicenseClass(int ID, string Name, string Description,
            byte MinAge, byte Validity, float Fees)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsSettings.ConnectionString);
            string Query = @"Update LicenseClasses 
                          Set ClassName=@ClassName,
                              ClassDescription=@ClassDescription,
                              MinimumAllowedAge=@MinimumAllowedAge,
                              DefaultValidityLength=@DefaultValidityLength,
                              ClassFees=@ClassFees

                              Where LicenseClassID=@LicenseClassID; ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", ID);
            command.Parameters.AddWithValue("@ClassName", Name);
            command.Parameters.AddWithValue("@ClassDescription", Description);
            command.Parameters.AddWithValue("@MinimumAllowedAge", MinAge);
            command.Parameters.AddWithValue("@DefaultValidityLength", Validity);
            command.Parameters.AddWithValue("@ClassFees", Fees);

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
            return (RowsAffected > 0);
        }
    }
}

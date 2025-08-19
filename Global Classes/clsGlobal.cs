using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;
using Microsoft.Win32;


namespace DVLD.Classes
{
    internal static class clsGlobal
    {
        public static clsUsers CurrentUser;
        private const string Path = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {

            string NameVariable1 = "UserName";
            string NameVariable2 = "Password";

            try
            {
                Registry.SetValue(Path, NameVariable1, Username, RegistryValueKind.String);
                Registry.SetValue(Path, NameVariable2, Password, RegistryValueKind.String);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {

            string NameVariable1 = "UserName";
            string NameVariable2 = "Password";

                try
                {
                    Username = Registry.GetValue(Path, NameVariable1, null) as string;
                    Password = Registry.GetValue(Path, NameVariable2, null) as string;
                    return true;


                }
                catch (Exception ex)
                {
                    return false;
                }
            
        }
    }
}
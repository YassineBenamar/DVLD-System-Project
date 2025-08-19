using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsCountries
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountries()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }
        private clsCountries(int ID, string CountryName)
        {
            this.CountryID = ID;
            this.CountryName = CountryName;
        }

        public static DataTable GetAllCountries()
        {
            return clsCountriesData.GetAllCountries();
        }
        public static clsCountries FindByID(int ID)
        {
            string CountryName = "";
            if (clsCountriesData.FindByID(ID, ref CountryName))
                return new clsCountries(ID, CountryName);
            else
                return null;
        }
        public static clsCountries FindByString(string CountryName)
        {
            int ID = -1;
            if (clsCountriesData.FindByString(CountryName, ref ID))
                return new clsCountries(ID, CountryName);
            else
                return null;
        }

    }
}

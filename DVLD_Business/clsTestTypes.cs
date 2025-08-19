using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTestTypes
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.Update;
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };     
        public enTestType TestAppID {get;set;}
        public string TestAppTitle { get; set; }
        public string TestAppDescription { get; set;}
        public float TestAppFees { get; set;}

        public clsTestTypes()
        {
            this.TestAppID=enTestType.VisionTest;
            this.TestAppTitle = "";
            this.TestAppDescription = "";
            this.TestAppFees = 0;

            Mode = enMode.AddNew;
        }
        private clsTestTypes(enTestType ID,string Title,string Description,float Fees)
        {
            this.TestAppID=ID;
            this.TestAppTitle = Title;
            this.TestAppDescription = Description;
            this.TestAppFees = Fees;

            Mode = enMode.Update;
        }
        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }
        public static clsTestTypes FindTestTypesByID(enTestType TestTypeID)
        {
            string Title = "", Descirption = "";
            float Fees = 0;

            if(clsTestTypesData.FindTestTypeByID((int) TestTypeID,ref Title,ref Descirption,
                 ref Fees))
            {
                return new clsTestTypes(TestTypeID, Title, Descirption,Fees);
            }
            else
            {
                return null;
            }
        }
        public bool UpdateTestTypes()
        {
            return clsTestTypesData.UpdateTestTypes((int)this.TestAppID,
                this.TestAppTitle, this.TestAppDescription, this.TestAppFees);
        }
        public bool Save()
        {
            return UpdateTestTypes();
        }
    }
}

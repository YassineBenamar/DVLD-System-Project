using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD_Business.clsTestTypes;

namespace DVLD_Business
{
    public class clsLicenseClasses
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte ValidityLength { get; set; }
        public float ClassFees { get; set; }

        public clsLicenseClasses()
        {
            this.LicenseClassID = -1;
            this.ClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = 18;
            this.ValidityLength = 10;
            this.ClassFees = 0;

            Mode = enMode.AddNew;
        }
        private clsLicenseClasses(int ID, string Name, string Description,
            byte Age, byte Validity, float Fees)
        {
            this.LicenseClassID = ID;
            this.ClassName = Name;
            this.ClassDescription = Description;
            this.MinimumAllowedAge = Age;
            this.ValidityLength = Validity;
            this.ClassFees = Fees;

            Mode = enMode.Update;
        }
        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassesData.GetAllLicenseClasses();
        }
        public static clsLicenseClasses FindLicenseClassByID(int licenseClass)
        {
            string Title = "", Descirption = "";
            byte Age = 18, Validity = 10;
            float Fees = 0;

            if (clsLicenseClassesData.FindLicenseClassByID(licenseClass,
                ref Title, ref Descirption, ref Age, ref Validity, ref Fees))
            {
                return new clsLicenseClasses(licenseClass, Title, Descirption,
                    Age, Validity, Fees);
            }
            else
            {
                return null;
            }
        }
        public static clsLicenseClasses FindLicenseClassByName(string Title)
        {

            int licenseClassID = -1;
            string Descirption = "";
            byte Age = 18, Validity = 10;
            float Fees = 0;

            if (clsLicenseClassesData.FindLicenseClassByName(Title,
                ref licenseClassID, ref Descirption, ref Age, ref Validity, ref Fees))
            {
                return new clsLicenseClasses(licenseClassID, Title, Descirption,
                    Age, Validity, Fees);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewLicenseClass()
        {
            this.LicenseClassID = clsLicenseClassesData.AddNewLicenseClass(
            this.ClassName, this.ClassDescription, this.MinimumAllowedAge,
            this.ValidityLength, this.ClassFees);

            return (this.LicenseClassID != -1);
        }
        private bool _UpdateLicenseClass()
        {
            return clsLicenseClassesData.UpdateLicenseClass(this.LicenseClassID,
                this.ClassName, this.ClassDescription, this.MinimumAllowedAge,
                this.ValidityLength, this.ClassFees);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicenseClass())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicenseClass();

            }

            return false;
        }
    }
}

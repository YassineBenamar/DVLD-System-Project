using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsDrivers
    {
        public enum enMode { AddNew=0,Update=1}
        public enMode Mode = enMode.AddNew;
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPeople PersonInfo;
        public int UserID { get; set; }
        public DateTime DateCreation { get; set; }

        public clsDrivers()
        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.UserID = -1;
            this.DateCreation = DateTime.Now;

            Mode = enMode.AddNew;
        }
        public clsDrivers(int DriverID,int PersonID, int UserID,
            DateTime CreationDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPeople.Find(PersonID);
            this.UserID = UserID;
            this.DateCreation = CreationDate;

            Mode = enMode.Update;
        }
        public static DataTable GetAllDrivers()
        {
            return clsDriversData.GetAllDrivers();
        }
        public static clsDrivers FindByDriverID(int DriverID)
        {
            int PersonID = -1, UserID = -1;
            DateTime DateCreation = DateTime.Now;

            if (clsDriversData.FindDriverByID(DriverID, ref PersonID, ref UserID,
                ref DateCreation))
            {
                return new clsDrivers(DriverID, PersonID, UserID, DateCreation);
            }
            else
                return null;

        }
        public static clsDrivers FindByPersonID(int PersonID)
        {
            int DriverID = -1, UserID = -1;
            DateTime DateCreation = DateTime.Now;

            if (clsDriversData.FindDriverByPersonID(PersonID, ref DriverID, ref UserID,
                ref DateCreation))
            {
                return new clsDrivers(DriverID, PersonID, UserID, DateCreation);
            }
            else
                return null;
        }
        private bool _AddNewDriver()
        {
            this.DriverID = clsDriversData.AddNewDriver(this.PersonID, this.UserID);
            return (this.DriverID != -1);
        }
        private bool _UpdateDriverInfo()
        {
            return clsDriversData.UpdateDriverInfo(this.DriverID, this.PersonID,
                this.UserID);
        }
        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicense(DriverID);
        }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternationalLicenses(DriverID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewDriver())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return _UpdateDriverInfo();
                    }
            }
            return false;
        }

    }
}

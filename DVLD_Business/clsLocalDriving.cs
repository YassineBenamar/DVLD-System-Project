using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static DVLD_Business.clsLicenseClasses;

namespace DVLD_Business
{
    public class clsLocalDriving:clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int LocalDrivingID { get; set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClasses ClassInfo;
  
        public string PersonFullName
        {
            get { return base.FullName;  }
        }
       
        public clsLocalDriving()
        {
            this.LocalDrivingID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;
        }
        private clsLocalDriving(int LocalID,int AppID, int PersonID, 
            DateTime AppDate, enApplicationStatus AppStatus,
             int AppTypeID, DateTime LastStatDate, float Fees, int UserID, 
             int LicenseClassID)
        {
            this.LocalDrivingID = LocalID;

            this.ApplicationID = AppID;

            this.PersonID = PersonID;

            this.ApplicationDate = AppDate;

            this.ApplicationStatus = AppStatus;

            this.ApplicationTypeID = AppTypeID;

            this.LastStatusDate = LastStatDate;

            this.PaidFees = Fees;

            this.CreatedByUserID = UserID;

            this.LicenseClassID = LicenseClassID;
            ClassInfo=clsLicenseClasses.FindLicenseClassByID(LicenseClassID);

            Mode = enMode.Update;
        }
        public static DataTable GetAllLocalDriverApp()
        {
            return clsLocalDrivingData.GetAllLocalDriverApp();
        }
        public static clsLocalDriving FindLocalDriveByLocalID(int LocalID)
        {
            int AppID = -1, LicenseClassID = -1;

            if (clsLocalDrivingData.FindLocalDriveByLocalID(LocalID,
                ref AppID, ref LicenseClassID))
            {
                clsApplication Application = clsApplication.FindByID(AppID);
                return new clsLocalDriving(LocalID, Application.ApplicationID,
                    Application.PersonID, Application.ApplicationDate,
                    Application.ApplicationStatus, Application.ApplicationTypeID,
                    Application.LastStatusDate, Application.PaidFees,
                    Application.CreatedByUserID,LicenseClassID);
            }
            else
            {
                return null;
            }
        }
        public static clsLocalDriving FIndLocalDriveByApplicationID(int ApplicationID)
        {
            int LocalDrivingID = -1, LicenseClassID = -1;

            if (clsLocalDrivingData.FindLocalDriveByApplicationID(ApplicationID,
                ref LocalDrivingID,ref LicenseClassID))
            {
                clsApplication Application = clsApplication.FindByID(ApplicationID);
                return new clsLocalDriving(LocalDrivingID, Application.ApplicationID,
                    Application.PersonID, Application.ApplicationDate,
                    Application.ApplicationStatus, Application.ApplicationTypeID,
                    Application.LastStatusDate, Application.PaidFees,
                    Application.CreatedByUserID, LicenseClassID);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewLocalDrive()
        {
            this.LocalDrivingID = clsLocalDrivingData.AddNewLocalDrive(this.ApplicationID,
               this.LicenseClassID);

            return (this.LocalDrivingID != -1);
        }
        private bool _UpdateLocalDrive()
        {
            return clsLocalDrivingData.UpdateLocalDrive(this.LocalDrivingID,
                this.ApplicationID,this.LicenseClassID);
        }
        public bool DeleteLocalDrive()
        {
            bool IsLocalDrivingDeleted = false;
            bool IsBaseApplicationDelted = false;
            IsLocalDrivingDeleted = clsLocalDrivingData.DeleteLocalDrive(this.LocalDrivingID);

            if (!IsLocalDrivingDeleted)
                return false;

            IsBaseApplicationDelted = base.DeleteApplication();
            return IsBaseApplicationDelted;
        }
        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID()!=-1);
           
        }
        public bool DoesPassTestType(clsTestTypes.enTestType TestTypeID)
        {
            return clsLocalDrivingData.DoesPassTestType(this.LocalDrivingID, (int)TestTypeID);
        }
        public static bool DoesPassTestType(int LocalDrivingID,clsTestTypes.enTestType TestTypeID)
        {
            return clsLocalDrivingData.DoesPassTestType(LocalDrivingID, (int)TestTypeID);
        }
        public bool DoesAttendTestType(clsTestTypes.enTestType TestTypeID)
        {
            return clsLocalDrivingData.DoesAttendTestType(this.LocalDrivingID, (int)TestTypeID);
        }
        public static byte GetPassedTestCount(int LocalDrivingID)
        {
            return clsTests.GetPassedTestCount(LocalDrivingID);
        }
        public byte GetPassedTestCount()
        {
            return clsTests.GetPassedTestCount(this.LocalDrivingID);
        }
        public bool PassedAllTests()
        {
            return clsTests.PassedAllTests(this.LocalDrivingID);
        }
        public static bool PassedAllTests(int LocalDriveID)
        {
            return clsTests.PassedAllTests(LocalDriveID);
        }
        public static int GetApplicationIDByLocaDriveID(int LocalDrivingID)
        {
            return clsLocalDrivingData.GetApplicationIDByLocaDriveID(LocalDrivingID);
        }
        public int TotalTrialsPerTest( int TestTypeID)
        {
            return clsLocalDrivingData.TotalTrialsPerTest(
                this.LocalDrivingID, TestTypeID);
        }
        public static byte TotalTrialsPerTest(int LocalDriveID, int TestTypeID)
        {
            return clsLocalDrivingData.TotalTrialsPerTest(
                LocalDriveID, TestTypeID);
        }
        public bool IsThereAnActiveScheduledTest(int TestTypeID)
        {
            return clsLocalDrivingData.IsThereAnActiveScheduledTest(this.LocalDrivingID, TestTypeID);
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDriveID,int TestTypeID)
        {
            return clsLocalDrivingData.IsThereAnActiveScheduledTest(LocalDriveID,TestTypeID);
        }
        public clsTests GetLastTestPerTestType(clsTestTypes.enTestType TestTypeID)
        {
            return clsTests.FindLasttestPerPersonAndLicenseClassAndTestType(this.PersonID, this.LicenseClassID, (int)TestTypeID);
        }
        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.PersonID, this.LicenseClassID);
        }
        public int IssueLicenseForTheFirstTime(string Notes,int CreatedByUserID)
        {
            int DriverID = -1;

            clsDrivers Driver = clsDrivers.FindByPersonID(this.PersonID);

            if (Driver == null)
            {
                Driver = new clsDrivers();
                Driver.PersonID = this.PersonID;
                Driver.UserID = CreatedByUserID;

                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }

            }

            else
            DriverID = Driver.DriverID;

            clsLicense License = new clsLicense();

            License.ApplicationID = this.ApplicationID;
            License.DriverID = DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.ClassInfo.ValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.ClassInfo.ClassFees;
            License.IsActive = true;
            License.IssueReason =clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = CreatedByUserID;

            if (License.Save())
            {
                this.SetComplete();
                return License.LicenseID;
            }
            else
                return -1;
        }
        public static int FindDriverIDByLocalDriveID(int LocalDriveID)
        {
            return clsLocalDrivingData.FindDriverIDByLocalDriveID(LocalDriveID);
        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;

            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewLocalDrive())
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
                        return _UpdateLocalDrive();
                    }

            }
            return false;
        }

    }
}

using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplace = 3, LostReplace = 4 };
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public clsDrivers DriverInfo;
        public int LicenseClassID { get; set; }
        public clsLicenseClasses LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssueReason);
            }
        }
        public clsDetainedLicense DetainedInfo { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsDetained
        {
            get { return clsDetainedLicense.IsLicenseDetained(this.LicenseID); }
        }
        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }
        private clsLicense(int LicenseID, int AppID, int DriverID, int ClassID, DateTime Date,
            DateTime ExpDate, string Notes, float Fees, bool IsActive,
            enIssueReason IssueReason, int UserID)
        {
            this.LicenseID = LicenseID;

            this.ApplicationID = AppID;

            this.DriverID = DriverID;
            DriverInfo = clsDrivers.FindByDriverID(DriverID);

            this.LicenseClassID = ClassID;
            LicenseClassInfo = clsLicenseClasses.FindLicenseClassByID(ClassID);

            this.IssueDate = Date;
            this.ExpirationDate = ExpDate;
            this.Notes = Notes;
            this.PaidFees = Fees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = UserID;
            this.DetainedInfo = clsDetainedLicense.FindDetainLicenseByLicenseID(this.LicenseID);

            Mode = enMode.Update;
        }
        public static DataTable GetAllLicenses()
        {
            return clsLicensesData.GetAllLicenses();
        }
        public static clsLicense FindLicenseByID(int LicenseID)
        {
            int AppID = -1, DriverID = -1, UserID = -1, ClassID = -1;
            DateTime Date = DateTime.Now, ExpDate = DateTime.Now;
            string Notes = "";
            float Fees = 0;
            bool IsActive = true;
            byte Reason = 1;

            if (clsLicensesData.FindByLicenseID(LicenseID, ref AppID, ref DriverID,
                ref ClassID, ref Date, ref ExpDate, ref Notes, ref Fees, ref IsActive,
                ref Reason, ref UserID))
            {
                return new clsLicense(LicenseID, AppID, DriverID, ClassID, Date, ExpDate,
                    Notes, Fees, IsActive, (enIssueReason)Reason, UserID);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicensesData.AddNewLicense(this.ApplicationID, this.DriverID,
                this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);

            return (LicenseID != -1);
        }
        private bool _UpdateLicenseInfo()
        {
            return clsLicensesData.UpdateLicense(this.LicenseID, this.ApplicationID,
                this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate,
                this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason,
                this.CreatedByUserID);
        }
        public static string GetIssueReasonText(enIssueReason issueReason)
        {
            switch (issueReason)
            {
                case enIssueReason.FirstTime:
                    return "FirstTime";

                case enIssueReason.Renew:
                    return "Renew";

                case enIssueReason.DamagedReplace:
                    return "Replacement for Damaged";

                case enIssueReason.LostReplace:
                    return "Replacement for Lost";

                default:
                    return "First Time";
            }
        }
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1);
        }
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicensesData.GetActiveLicenseIbyPersonID(PersonID, LicenseClassID);
        }
        public static DataTable GetDriverLicense(int DriverID)
        {
            return clsLicensesData.GetDriverLicenses(DriverID);
        }
        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewLicense())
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
                        return _UpdateLicenseInfo();
                    }

            }
            return false;
        }
        public bool DesactivateCurrentLicense()
        {
            return clsLicensesData.DesactivateLicense(this.LicenseID);
        }
        public clsLicense RenewLicense(string Notes, int UserID)
        {
            clsApplication Application = new clsApplication();
            Application.PersonID = DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationTypes.RenewDriving;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsAppTypes.FindApplicationTypes(Application.ApplicationTypeID).ApplicationFees;
            Application.CreatedByUserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = DriverID;
            NewLicense.LicenseClassID = LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(LicenseClassInfo.ValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID = UserID;

            if (!NewLicense.Save())
            {
                return null;
            }

            DesactivateCurrentLicense();
            return NewLicense;
        }
        public clsLicense ReplaceLicense(enIssueReason IssueReason, int UserID)
        {
            clsApplication Application = new clsApplication();
            Application.PersonID = DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = ((int)IssueReason);
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsAppTypes.FindApplicationTypes((int)IssueReason).ApplicationFees;
            Application.CreatedByUserID = UserID;

            if (!Application.Save())
                return null;

            clsLicense _NewLicense = new clsLicense();
            _NewLicense.ApplicationID = Application.ApplicationID;
            _NewLicense.DriverID = this.DriverID;
            _NewLicense.LicenseClassID = this.LicenseClassID;
            _NewLicense.IssueDate = DateTime.Now;
            _NewLicense.ExpirationDate = this.ExpirationDate;
            _NewLicense.Notes = this.Notes;
            _NewLicense.PaidFees = 0;
            _NewLicense.IsActive = true;
            _NewLicense.IssueReason = IssueReason;
            _NewLicense.CreatedByUserID = UserID;

            if (!_NewLicense.Save())
                return null;

            DesactivateCurrentLicense();
            return _NewLicense;

        }
        public int DetainLicense(float FineFees,int CreatUserID)
        {
            clsDetainedLicense NewDetain = new clsDetainedLicense();
            NewDetain.LicenseID = this.LicenseID;
            NewDetain.DetainDate = DateTime.Now;
            NewDetain.FineFees = FineFees;
            NewDetain.CreatedUserID = CreatUserID;
            NewDetain.IsReleased = false;

            if(!NewDetain.Save())
            {
                return -1;
            }

            return NewDetain.DetainID;
        }
        public bool ReleaseDetainedLicense(ref int ApplicationID,int ReleaseUserID)
        {
            clsApplication Application = new clsApplication();
            Application.PersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationTypes.ReleaseDetainedDriving;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.LastStatusDate = DateTime.Now;

            Application.PaidFees = clsAppTypes.FindApplicationTypes(
                                   Application.ApplicationTypeID).ApplicationFees;

            Application.CreatedByUserID = ReleaseUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = Application.ApplicationID;

            return this.DetainedInfo.ReleaseDetainedLicense(ReleaseUserID, Application.ApplicationID);
        }
    }
   
}

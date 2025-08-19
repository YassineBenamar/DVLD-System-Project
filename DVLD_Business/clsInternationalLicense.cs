using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsInternationalLicense:clsApplication
    {
        public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public clsDrivers DriverInfo;
        public int IssuedLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int UserID { get; set; }
        public clsInternationalLicense()
        {
            this.ApplicationTypeID = (int)clsApplication.enApplicationTypes.NewInternational;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = true;

            Mode = enMode.AddNew;
        }
        private clsInternationalLicense(int AppID,int PersonID,DateTime AppDate,
            enApplicationStatus AppStatus,DateTime LastStatusDate,float Fees,
            int UserID, int InterLicenseID,int DriverID,int IssueLocalID,
            DateTime IssueDate,DateTime ExpDate,bool IsActive)
        {
            this.ApplicationID = AppID;
            this.PersonID = PersonID;
            this.ApplicationDate = AppDate;
            this.ApplicationTypeID = (int)enApplicationTypes.NewInternational;
            this.ApplicationStatus = AppStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = Fees;
            this.UserID = UserID;

            this.InternationalLicenseID = InterLicenseID;
            this.DriverID = DriverID;
            this.DriverInfo = clsDrivers.FindByDriverID(DriverID);
            this.IssuedLocalLicenseID = IssueLocalID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpDate;
            this.IsActive = IsActive;

            Mode = enMode.Update;
        }
        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationLicenses();
        }
        public static clsInternationalLicense FindInterLicenseByID(int InterLicenseID)
        {
            int AppID = -1, DriverID = -1, IssueLocalID = -1, UserID = -1;
            DateTime IssueDate = DateTime.Now, ExpDate = DateTime.Now;
            bool IsActive = true;

            if (clsInternationalLicenseData.FindInternationalLicenseWithInterID(
                InterLicenseID, ref AppID, ref DriverID, ref IssueLocalID,
                ref IssueDate, ref ExpDate, ref IsActive, ref UserID))
            {
                clsApplication Application = clsApplication.FindByID(AppID);

                return new clsInternationalLicense(Application.ApplicationID,
                    Application.PersonID,Application.ApplicationDate,
                    Application.ApplicationStatus,Application.LastStatusDate,
                    Application.PaidFees,Application.CreatedByUserID,
                    InterLicenseID, DriverID,IssueLocalID, IssueDate, ExpDate, 
                    IsActive);
            }
            else
                return null;
        }
        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }
        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(
                this.ApplicationID, this.DriverID, this.IssuedLocalLicenseID,
                this.IssueDate, this.ExpirationDate, this.IsActive, this.UserID);

            return this.InternationalLicenseID != -1;
        }
        private bool _UpdateInternationalLicenseInfo()
        {
            return clsInternationalLicenseData.UpdateInternationalLicenseInfo(this.InternationalLicenseID,
                this.ApplicationID,this.DriverID,this.IssuedLocalLicenseID,
                this.IssueDate,this.ExpirationDate,this.IsActive,this.UserID);
        }
        public static int GetActiveInterLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(
                DriverID);
        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if (!base.Save())
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateInternationalLicenseInfo();
            }
            return false;
        }
    }
}

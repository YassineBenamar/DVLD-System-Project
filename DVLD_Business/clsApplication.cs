using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enApplicationTypes { NewLocalDriving=1, RenewDriving=2,
        ReplaceLostDriving=3, ReplaceDamageDriving=4,
            ReleaseDetainedDriving=5,NewInternational=6,RetakeTest=8};
        public enum enApplicationStatus { New=1,Cancelled=2,Completed=3};
        public int ApplicationID { get; set; }
        public int PersonID { get; set; }
        public string FullName
        {
            get
            {
                return clsPeople.Find(PersonID).FullName;
            }
        }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public clsAppTypes AppTypesInfo;
        public enApplicationStatus ApplicationStatus { get;set; }
        public string StatusText
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";

                    case enApplicationStatus.Cancelled:
                        return "Cancelled";

                    case enApplicationStatus.Completed:
                        return "Completed";

                    default:
                        return "Unknown";
                }
            }
        }
        public DateTime LastStatusDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers UserInfo;
        public clsApplication()
        {
            this.ApplicationID = -1;
            this.PersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New ;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }
        private clsApplication(int AppID,int PersonID,DateTime AppDate,
            enApplicationStatus AppStatus,
             int AppTypeID,DateTime LastStatDate,float Fees,int UserID)
        {
            this.ApplicationID = AppID;
            this.PersonID = PersonID;
            this.ApplicationDate = AppDate;
            this.ApplicationStatus = AppStatus;
            this.ApplicationTypeID = AppTypeID;
            this.AppTypesInfo = clsAppTypes.FindApplicationTypes(AppTypeID);
            this.LastStatusDate = LastStatDate;
            this.PaidFees = Fees;
            this.CreatedByUserID = UserID;
            this.UserInfo = clsUsers.FindByUserID(UserID);

            Mode = enMode.Update;
        }
        public static DataTable GetAllApplications()
        {
            return clsApplicationData.GetAllApplication();
        }
        public static clsApplication FindByID(int ApplicationID)
        {
            int PersonID = -1, AppTypeID = -1, UserID = -1;

            enApplicationStatus AppStat;
            byte AppStatusID = 1;

            DateTime AppDate = DateTime.Now, LastStatDate = DateTime.Now;
            float Fees = 0;

            if (clsApplicationData.FindApplicationInfoByID(ApplicationID, ref PersonID,
                ref AppDate,ref AppTypeID,ref AppStatusID,ref LastStatDate,ref Fees,
                ref UserID))
            {
                 AppStat = (enApplicationStatus)AppStatusID;

                return new clsApplication(ApplicationID, PersonID, AppDate, AppStat,
                    AppTypeID, LastStatDate, Fees, UserID);
            }
            else
            {
                return null;
            }


        }
        protected bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(this.PersonID,
                this.ApplicationDate, this.ApplicationTypeID, (byte) this.ApplicationStatus,
                this.LastStatusDate, this.PaidFees, this.CreatedByUserID);

            return (this.ApplicationID != -1);
        }
        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(this.ApplicationID,
                this.PersonID, this.ApplicationDate, this.ApplicationTypeID,
                (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, 
                this.CreatedByUserID);
        }
        public bool DeleteApplication()
        {
            return clsApplicationData.DeleteApplication(this.ApplicationID);
        }
        public static bool IsApplicationExist(int ApplicationID)
        {
            return clsApplicationData.IsApplicationExist(ApplicationID);
        }
        public bool Cancel()
        {
            return clsApplicationData.UpdateStatus(ApplicationID,2);
        }
        public bool SetComplete()
        {
            return clsApplicationData.UpdateStatus(ApplicationID, 3);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplication();

            }

            return false;
        }
        public static int GetActiveApplicationIDForLicenseClass(int PersonID,
            clsApplication.enApplicationTypes AppTypeID,int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(
                PersonID, (int)AppTypeID, LicenseClassID);
        }
    }
}

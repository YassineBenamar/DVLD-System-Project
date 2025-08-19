using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew=0,Update=1};
        enMode Mode = enMode.AddNew;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public float FineFees { get; set; }
        public int CreatedUserID { get; set; }
        public clsUsers CreatedUserInfo { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedUserID { get; set; }
        public clsUsers ReleasedUserInfo { get; set; }
        public int ReleaseApplicationID { get; set; }
        public clsDetainedLicense()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.MaxValue;
            this.ReleasedUserID = -1;
            this.ReleaseApplicationID = -1;

            Mode = enMode.AddNew;
        }
        private clsDetainedLicense (int DetainID,int LicenseID,DateTime DetainDate,
            float Fees,int CreatUserID,bool IsReleased,DateTime ReleaseDate,
            int ReleaseUserID,int ReleaseAppID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = Fees;
            this.CreatedUserID = CreatUserID;
            this.CreatedUserInfo = clsUsers.FindByUserID(this.CreatedUserID);
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedUserID = ReleaseUserID;
            this.ReleasedUserInfo = clsUsers.FindByUserID(this.ReleasedUserID);
            this.ReleaseApplicationID = ReleaseAppID;

            this.Mode = enMode.Update;
        }

        public static DataTable GetAllDetainedLicenses()
        {
           return clsDetainedLicenseData.GetAllDetainedLicenses();
        }
        public static clsDetainedLicense FindDetainLicenseByDetainID(int DetainID)
        {
            int LicenseID = -1, CreatedUserID = -1, ReleasedUserID = -1, ReleaseAppID = -1;
            DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.MaxValue;
            float FinesFees = 0;
            bool IsReleased = false;
            if (clsDetainedLicenseData.FindDetainedLicenseByDetainID(DetainID, ref LicenseID,
                ref DetainDate, ref FinesFees, ref CreatedUserID, ref IsReleased,
                ref ReleaseDate, ref ReleasedUserID, ref ReleaseAppID))

                return new clsDetainedLicense(DetainID,LicenseID,DetainDate,FinesFees,
                    CreatedUserID,IsReleased,ReleaseDate,ReleasedUserID,ReleaseAppID);
            else
                return null;
        }
        public static clsDetainedLicense FindDetainLicenseByLicenseID(int LicenseID)
        {
            int DetainID = -1, CreatedUserID = -1, ReleasedUserID = -1, ReleaseAppID = -1;
            DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.MaxValue;
            float FinesFees = 0;
            bool IsReleased = false;
            if (clsDetainedLicenseData.FindDetainedLicenseByLicenseID(LicenseID, ref DetainID,
                ref DetainDate, ref FinesFees, ref CreatedUserID, ref IsReleased,
                ref ReleaseDate, ref ReleasedUserID, ref ReleaseAppID))

                return new clsDetainedLicense(DetainID, LicenseID ,DetainDate, FinesFees,
                    CreatedUserID, IsReleased, ReleaseDate, ReleasedUserID, ReleaseAppID);
            else
                return null;
        }
        private bool _AddNewDetainedLicense()
        {
            this.DetainID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID,
                this.DetainDate, this.FineFees, this.CreatedUserID);

            return (DetainID != -1);
        }
        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainID,
                this.LicenseID, this.DetainDate, this.FineFees, this.CreatedUserID);
        }
        public bool ReleaseDetainedLicense(int ReleasedUserID,int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainID,
                ReleasedUserID,ReleaseApplicationID);
        }
        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewDetainedLicense())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;

                    }
                case enMode.Update:
                    {
                       return _UpdateDetainedLicense();
                       
                    }
                   
            }
            return false;
        }
    }
}

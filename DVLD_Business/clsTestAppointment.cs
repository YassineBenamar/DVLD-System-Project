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
    public class clsTestAppointment:clsLocalDriving
    {
        public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.AddNew;
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public float Fees { get; set; }
        public int UserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestAppInfo { get; set; }
     
        public int TestID
        {
            get { return _GetTestID(); }
        }
        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = (int)clsTestTypes.enTestType.VisionTest;
            this.AppointmentDate = DateTime.Now;
            this.Fees = 0;
            this.UserID = -1;
            this.RetakeTestApplicationID = -1;

            Mode = enMode.AddNew;
        }
        private clsTestAppointment(int TestAppointID,int TestTypeID,int LocalDriveID,
            DateTime AppointDate,float Fees,int UserID,bool IsLocked,int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointID;

            this.TestTypeID = TestTypeID;

            this.LocalDrivingID = LocalDriveID;                

            this.AppointmentDate = AppointDate;
            this.Fees = Fees;

            this.UserID = UserID;

            this.IsLocked = IsLocked;

            this.RetakeTestApplicationID = RetakeTestApplicationID;

            this.RetakeTestAppInfo = clsApplication.FindByID(RetakeTestApplicationID);

            Mode = enMode.Update;
        }
        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentsData.GetAllTestAppointments();
        }
        public static clsTestAppointment FindTestAppointmentByID(int TestAppointID)
        {
            int TestTypeID = -1, LocalDrivingID = -1, UserID = -1;
            DateTime AppointDate = DateTime.Now;
            float Fees = 0;
            bool IsLocked = false;
            int RetakeTestApplicationID = -1;

            if (clsTestAppointmentsData.FindTestAppointmentByID(TestAppointID, ref TestTypeID,
                ref LocalDrivingID, ref AppointDate, ref Fees, ref UserID, ref IsLocked,ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(TestAppointID, TestTypeID, LocalDrivingID, AppointDate,
                    Fees, UserID, IsLocked,RetakeTestApplicationID);
            }
            else
                return null;
        }
        public DataTable GetTestAppointmentByTestType(int TestTypeD)
        {
            return clsTestAppointmentsData.GetTestAppointmentByTestType(
                this.LocalDrivingID, TestTypeID);
        }
        public static DataTable GetTestAppointmentByTestType(int LocalDrvingID,
            int TestTypeID)
        {
            return clsTestAppointmentsData.GetTestAppointmentByTestType(
                LocalDrvingID, TestTypeID);
        }

        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentsData.AddNewTestAppointment(
                this.TestTypeID, this.LocalDrivingID, this.AppointmentDate, this.Fees,
                this.UserID,this.RetakeTestApplicationID);

            return this.TestAppointmentID != -1;
        }
        private bool _UpdateTestAppointmentInfo()
        {
            return clsTestAppointmentsData.UpdateTestAppointmentInfo(this.TestAppointmentID,
                this.TestTypeID, this.LocalDrivingID, this.AppointmentDate, this.Fees,
                this.UserID,this.IsLocked,this.RetakeTestApplicationID);
        }
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewTestAppointment())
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
                        return _UpdateTestAppointmentInfo();
                    }

            }
            return false;
        }
        private int _GetTestID()
        {
            return clsTestAppointmentsData.GetTestID(TestAppointmentID);
        }
    }
}

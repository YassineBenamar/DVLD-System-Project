using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsTests

    {
        public enum enMode { AddNew=0,Update=1};
        enMode Mode = enMode.AddNew;

        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointInfo { get; set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
        public clsTests()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }
        private clsTests(int TestID,int TestAppointID,bool Result,string Notes,
            int UserID)
        {
            this.TestID = TestID;

            this.TestAppointmentID = TestAppointID;
            this.TestAppointInfo = clsTestAppointment.FindTestAppointmentByID(TestAppointID);

            this.TestResult = Result;

            this.Notes = Notes;

            this.CreatedByUserID = UserID;

            Mode = enMode.Update;
        }
        public static DataTable GetAllTest()
        {
            return clsTestsData.GetAllTests();
        }
        public static clsTests FindByTestID(int TestID)
        {
            int TestAppointID = -1, UserID = -1;
            bool TestResult = false;
            string Notes="";
            if (clsTestsData.FindByTestID(TestID, ref TestAppointID, ref TestResult,
                ref Notes, ref UserID))
            {
                return new clsTests(TestID, TestAppointID, TestResult, Notes, UserID);
            }
            else
                return null;
        }
        public static clsTests FindLasttestPerPersonAndLicenseClassAndTestType(
            int PersonID, int LicenseClassID, int TestTypeID)
        {
            int TestID = -1;
            int TestAppointID = -1, UserID = -1;
            bool TestResult = false;
            string Notes = "";

            if (clsTestsData.FindLastTestByPersonAndTestTypeAndLicenseClass(
                PersonID, TestTypeID, LicenseClassID, ref TestID, ref TestAppointID,
                ref TestResult, ref Notes, ref UserID))
            {
                return new clsTests(TestID, TestAppointID, TestResult, Notes, UserID);
            }
            else
                return null;
        }
        private bool _AddNewTestID()
        {
            this.TestID = clsTestsData.AddNewTest(this.TestAppointmentID,this.TestResult,
                this.Notes,this.CreatedByUserID);
            return this.TestID != -1;
        }
        private bool _UpdateTestInfo()
        {
            return clsTestsData.UpdateTestInfo(this.TestID, this.TestAppointmentID,
               this.TestResult,this.Notes,this.CreatedByUserID);
        }
        public static byte GetPassedTestCount(int LocalDriveID)
        {
            return clsTestsData.GetPassedTestCount(LocalDriveID);
        }
        public static bool PassedAllTests (int LocalDriveID)
        {
            return GetPassedTestCount(LocalDriveID) == 3;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestID())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTestInfo();

            }

            return false;
        }
    }
}

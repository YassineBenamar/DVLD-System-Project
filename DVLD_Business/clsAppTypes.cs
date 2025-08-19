using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsAppTypes
    {
        public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.Update;
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeName { get; set; }
        public float ApplicationFees { get; set; }

        public clsAppTypes()
        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeName = "";
            this.ApplicationFees = 0;

            Mode = enMode.AddNew;
        }
        private clsAppTypes(int AppTypeID,string AppTypeName,float AppFees)
        {
            this.ApplicationTypeID = AppTypeID;
            this.ApplicationTypeName = AppTypeName;
            this.ApplicationFees = AppFees;

            Mode = enMode.Update;
        }

        public static DataTable GetAllAppTypes()
        {
            return clsAppTypesData.GetAllApplicationTypes();
        }
        public static clsAppTypes FindApplicationTypes(int AppTypeID)
             
        {
            string appTypeID = "";
            float fees = 0;

            if (clsAppTypesData.FindApplicationTypes(AppTypeID, ref appTypeID, ref fees))
            {
                return new clsAppTypes(AppTypeID, appTypeID, fees);
            }
            else
                return null;

        }

        private bool _UpdateAppTypesFees()
        {
            return clsAppTypesData.UpdateApplicationTypes(this.ApplicationTypeID, 
                this.ApplicationTypeName,this.ApplicationFees);
        }
        public bool Save()
        {
            return _UpdateAppTypesFees();
        }
    }
}

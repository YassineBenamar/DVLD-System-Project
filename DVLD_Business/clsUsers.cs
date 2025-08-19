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
    public class clsUsers
    {
        public enum enMode { AddNew=0,Update=1};
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int PersonID { get; set; }

        public clsPeople PersonInfo;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        
        
        public clsUsers()
        {
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            
           
            Mode = enMode.AddNew;
        }
        private clsUsers(int userid,int personid,string username,
            string password,bool isactive)
            
        {
            this.UserID = userid;
            this.PersonID = personid;
            this.PersonInfo = clsPeople.Find(personid);
            this.UserName = username;
            this.Password = password;
            this.IsActive = isactive;

            Mode = enMode.Update;
        }

        public static clsUsers FindByUserID(int UserID)
        {
            int personID = -1;
            string username = "", password = "";
            bool isActive = false;
            if(clsUserData.FindByUserID(UserID,ref personID,ref username,
                ref password,ref isActive))
            {
                return new clsUsers(UserID,personID,username, password, isActive);
            }
            else
            {
                return null;
            }
        }
        public static clsUsers FindByUserName(string UserName)
        {
            int UserID = -1, PersonID = -1;
            string Password = "";
            bool IsActive = false;

            if(clsUserData.FindByUserName(UserName,ref PersonID,ref UserID,ref Password, ref IsActive))
                {
                return new clsUsers(UserID,PersonID, UserName, Password, IsActive);
                }
            else
            {
                return null;
            }
        }
        public static clsUsers FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if(clsUserData.FindUserByPersonID( PersonID,ref UserID ,ref UserName,
                ref Password, ref IsActive))
            {
                return new clsUsers(PersonID, UserID,UserName,Password,IsActive);
            }
            else
            {
                return null;
            }
        }
        public static clsUsers FindByUserAndPassword(string UserName,string Password)
        {
            int PersonID = -1, UserID = -1;
            bool IsActive = false;

            if (clsUserData.FindUserByUserNameAndPassword(UserName, Password,
                ref UserID,ref PersonID,ref IsActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, IsActive);
            }
            else
            {
                return null;
            }

        }
        private bool _AddNewUser()
        {
            this.Password = clsDataHelper.ComputeHash(this.Password);
            this.UserID = clsUserData.AddNewUser(this.PersonID,this.UserName, this.Password,
                this.IsActive);
            return (this.UserID != -1);
             
        }
        private bool _UpdateUserInfo()
        {
            this.Password = clsDataHelper.ComputeHash(this.Password);
            return clsUserData.UpdateUserInfo(this.UserID,this.PersonID, this.UserName,
                this.Password, this.IsActive);
        }
        public static DataTable GetAllUsers()
        {
            return clsUserData._GetAllUsers();
        }
        public static bool _DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
        public static bool IsUserExists(int UserID)
        {
            return clsUserData.IsUserExists(UserID);
        }
        public static bool IsUserExists(string UserName)
        {
            return clsUserData.IsUserExists(UserName);
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew :
                    {
                        if (_AddNewUser())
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
                              return  _UpdateUserInfo();
                            }
                   
            }
            return false;
        }

    }
}

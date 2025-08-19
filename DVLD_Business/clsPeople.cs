
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPeople
    {
        public enum enMode { Add = 0, Update = 1 };
        public enMode Mode = enMode.Add;
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        { get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; } }
        public short Gendor { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int NationalityID { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        private string _ImagePath;

        public string ImagePath
        {
            get { return _ImagePath; }
            set { _ImagePath = value; }
        }

        public clsCountries CountryInfo;

        public clsPeople()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.Gendor = -1;
            this.DateOfBirth = DateTime.Now;
            this.NationalityID = -1;
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.ImagePath = "";

            Mode = enMode.Add;
        }

        private clsPeople(int personID, string nationalNo, string firstName,
            string secondName, string thirdName, string lastName, short gendor,
            DateTime dateOfBirth, int nationalityID, string email, string phone,
            string address, string imagePath)
        {
            this.PersonID = personID;
            this.NationalNo = nationalNo;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.Gendor = gendor;
            this.DateOfBirth = dateOfBirth;
            this.NationalityID = nationalityID;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            this.ImagePath = imagePath;
            this.CountryInfo = clsCountries.FindByID(nationalityID);

            Mode = enMode.Update;
        }
        public static clsPeople Find(int ID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                Email = "", Phone = "", Address = "", ImagePath = "";
            short Gendor = 0; int NationalityID = -1;
            DateTime DateOfBirth = DateTime.Now;

            bool IsFound = clsPeopleData.FindByID(ID, ref NationalNo, ref FirstName, ref SecondName,
                ref ThirdName, ref LastName, ref Gendor, ref DateOfBirth, ref NationalityID, ref Phone,
                ref Email, ref Address, ref ImagePath);
               

            if (IsFound)
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName,
                    LastName, Gendor, DateOfBirth, NationalityID, Email, Phone, Address, ImagePath);
            }
            else
            {
                return null;
            }
        }
        public static clsPeople Find(string NationalNo)
        {
            int ID = -1, NationalityID = -1;
            short Gendor = 0;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "",
                Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;

            if (clsPeopleData.FindByNationalNo(NationalNo, ref ID, ref FirstName,
                ref SecondName, ref ThirdName, ref LastName, ref Gendor, ref DateOfBirth,
                ref NationalityID, ref Phone, ref Email, ref Address, ref ImagePath))
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName,
                    LastName, Gendor, DateOfBirth, NationalityID, Email, Phone, Address, ImagePath);
            }
            else
            {
                return null;
            }

        }
        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleData.AddNewPerson(this.NationalNo, this.FirstName,
                this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                this.Gendor, this.Address, this.Phone, this.Email, this.NationalityID,
                this.ImagePath);
            return (this.PersonID != -1);
        }
        private bool _UpdatePersonInfo()
        {
            return clsPeopleData.UpdatePersonInfo(this.PersonID, this.NationalNo, this.FirstName,
                this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                this.Gendor, this.Address, this.Phone, this.Email, this.NationalityID,
                this.ImagePath);
        }
        public static bool DeletePerson(int ID)
        {
            return clsPeopleData.DeletePerson(ID);
        }
        public static DataTable GetAllPeople()
        {
            return clsPeopleData._GetAllPeople();
        }
        public static bool IsPersonExist(int ID)
        {
            return clsPeopleData.IsPersonExist(ID);
        }
        public static bool IsPersonExist(string NationalNo)
        {
            return clsPeopleData.IsPersonExist(NationalNo);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    {
                        if (_AddNewPerson())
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
                        return _UpdatePersonInfo();
                    }
            }

            return false;

        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace businessLayer
{
    public class clsPerson   
    {
        public enum enGender { Male = 0, Female = 1 };
        public enum enMode { AddNew = 0, Update = 1 };
        
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }

        public string FirstName { get; set; }
       
        public string SecondName {  get; set; }

        public string ThirdName {  get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address {  get; set; }

        public string ImagePath {  get; set; }

        public int NationalityCountryID { get; set; }

        public string NationalNo { get; set; }

        public DateTime DateOfBirth { get; set; }
        public enGender Gender {  get; set; }


        public clsPerson() {

            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gender = enGender.Male;
            this.Email = "";
            this.Address = "";
            this.ImagePath = "";
            this.NationalityCountryID = -1;
            this.Phone = "";

            this.Mode = enMode.AddNew;

        }

        private clsPerson( int personID, string firstName,
            string secondName, string thirdName, string lastName, 
            string email, string phone, string address, string imagePath, 
            int nationalityCountryID, string nationalNo, DateTime dateOfBirth,
            enGender gender)
        {
            
            PersonID = personID;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            ImagePath = imagePath;
            NationalityCountryID = nationalityCountryID;
            NationalNo = nationalNo;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            this.Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonDataAccess.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.NationalNo, this.DateOfBirth, (byte)this.Gender, this.Phone
                , this.Email,  this.Address, this.NationalityCountryID, this.ImagePath);
            return (this.PersonID!=-1);
        }

        private bool _UpdatePerson()
        {
            return (clsPersonDataAccess.UpdatePerson(this.PersonID, this.FirstName, this.SecondName,
                this.ThirdName, this.LastName,this.NationalNo,this.DateOfBirth,(byte) this.Gender,
                this.Phone,this.Email,this.Address,this.NationalityCountryID,this.ImagePath));

        }
        public static bool DeletePerson(int PersonID)
        {

            return clsPersonDataAccess.DeletePerson(PersonID);

        }

        public static bool IsPersonExist (string NationalNo)
        {
            return clsPersonDataAccess.IsPersonExist(NationalNo);

        } 
        public static clsPerson Find(int PersonID)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                NationalNo = "", ImagePath = "", Address = "", Email = "", Phone = "";

          short Gender = -1 ; int NationalityCountryID =-1;

            DateTime DateOfBirth=DateTime.Now;

            if (clsPersonDataAccess.GetPersonInfoByID(PersonID, ref FirstName, ref SecondName
            , ref ThirdName, ref LastName, ref NationalNo, ref DateOfBirth
            , ref Gender, ref Phone, ref Email, ref Address,
            ref NationalityCountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName,
                    LastName, Email, Phone, Address, ImagePath, NationalityCountryID, NationalNo
                    , DateOfBirth, (enGender)Gender);

            }
            return null;

        }
        public static clsPerson FindByNationalNo(string NationalNo)
        {
            string FirstName = "", SecondName = "", ThirdName = "", LastName = ""
                            , ImagePath = "", Address = "", Email = "", Phone = "";

            short Gender = -1; int NationalityCountryID = -1,PersonID=-1;

            DateTime DateOfBirth = DateTime.Now;

            if (clsPersonDataAccess.GetPersonInfoByNationalNo(ref PersonID, ref FirstName, ref SecondName
            , ref ThirdName, ref LastName,  NationalNo, ref DateOfBirth
            , ref Gender, ref Phone, ref Email, ref Address,
            ref NationalityCountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName,
                    LastName, Email, Phone, Address, ImagePath, NationalityCountryID, NationalNo
                    , DateOfBirth,(enGender) Gender);

            }
            return null;

        }
        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        this.Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    case enMode.Update:
                    return _UpdatePerson();

                    
            }
            return false;

        }

        public static DataTable GetAllCanApplicatePeople ()
        {
            return clsPersonDataAccess.GetAllCanApplicatePeople();
        }

        public static DataTable GetAllPeopleNotUsers()
        {
            return clsPersonDataAccess.GetAllNotUsersPeople();
        }
        public static DataTable GetAllPeople()
        {
            return clsPersonDataAccess.GetAllPeople();
        }
    }
}

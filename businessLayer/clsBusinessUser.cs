using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsBusinessUser
    {
        public int UserID {  get; set; }
        public string UserName { get; set; }

        public int PersonID { get; set; }

        public string Password {  get; set; }

        public bool IsActive { get; set; }

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;
        public clsBusinessUser() {
            UserID = -1;
            PersonID = -1;
            IsActive = false;
            UserName = "";
            Password = "";
            Mode = enMode.AddNew;
        }
        private clsBusinessUser(int UserID,string UserName,int PersonID,string Password,bool IsActive)
        {


            this.UserID = UserID;
            this.UserName = UserName;
            this.PersonID = PersonID;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Mode = enMode.Update;
        }

        public static bool IsUserNameExist(string userName)
        {
            return clsUserDataAccess.IsUserNameExist(userName);
        }
        public static bool IsPersonIDExist(int PersonID)
        {
            return clsUserDataAccess.IsPersonIDExist(PersonID);
        }
        public static clsBusinessUser Find(int UserID)
        {
            string UserName = "", Password = "";
            int PersonID = -1;
            bool IsActive = false;

            if (clsUserDataAccess.GetUserInfoByUserID(UserID, ref UserName, ref Password
                , ref PersonID, ref IsActive))
            {
                return new clsBusinessUser(UserID, UserName, PersonID, Password, IsActive);

            }
            else
                return null;
        }
        public bool AddNewUser()
        {
            this.UserID = clsUserDataAccess.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return this.UserID != -1;
        }
        public bool UpdateUser()
        {
            return clsUserDataAccess.UpdateUser(this.UserID, this.UserName, this.Password, this.IsActive);
        }
        public static DataTable GetAllUsers()
        {
            
            return clsUserDataAccess.GetAllUsers();
        }
        public static clsBusinessUser GetUserInfoByUserNameAndPassword(string userName,string password)
        {
            int UserID = -1;

            int PersonID = -1;
          
            bool IsActive = false;

            if (clsUserDataAccess.GetUserInfoByUserNameAndPassword(ref UserID, userName, password, ref PersonID, ref IsActive)){
                return new clsBusinessUser(UserID, userName, PersonID, password, IsActive);

            }
            else { return null; }
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserDataAccess.DeleteUser(UserID);
        }

        public bool Save()
        {
            if (this.Mode == enMode.AddNew)
            {
                if(AddNewUser())
                {
                    this.Mode = enMode.Update;
                    return true;
                }
                else 
                    return false;
            }
            return UpdateUser();
        }
            
    }
}

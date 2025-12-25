using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public  class clsBusinessInternationalLicense
    {

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;
        public int InternationalLicenseID {  get; set; }
        
        public int     ApplicationID {  get; set; }

        public int       DriverID {  get; set; }

        public int      IssuedByLocalLicenseID {  get; set; }

        public DateTime IssuedDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public bool IsActive {  get; set; }

        public int CreatedByUserID {  get; set; }   


        public clsBusinessInternationalLicense() {
            InternationalLicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            IssuedByLocalLicenseID = -1;
            IssuedDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            IsActive = false;
            CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }
        private clsBusinessInternationalLicense(int internationalLicenseID, int applicationID, int driverID, int issuedByLocalLicenseID, DateTime issuedDate, DateTime expirationDate, bool isActive, int createdByUserID)
        {
            InternationalLicenseID = internationalLicenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            IssuedByLocalLicenseID = issuedByLocalLicenseID;
            IssuedDate = issuedDate;
            this.ExpirationDate = expirationDate;
            IsActive = isActive;
            CreatedByUserID = createdByUserID;
            Mode = enMode.Update;
        }

        public static DataTable GetInternationalLicenseApplications()
        {
            return clsInternationalLicenseDataAccess.GetAllApplications();
        }
        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseDataAccess.AddNewLicense(ApplicationID, DriverID, IssuedByLocalLicenseID, IssuedDate, this.ExpirationDate, IsActive, CreatedByUserID);
            return this.InternationalLicenseID > 0;
        }

        private bool _UpdateInternationalLicense()
        {
            return clsInternationalLicenseDataAccess.UpdateLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedByLocalLicenseID, IssuedDate, this.ExpirationDate, IsActive, CreatedByUserID);
        }

        public static clsBusinessInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int IssuedUsingLicenseID = -1;
            DateTime IssuedDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
         
            bool IsActive = false;
         
            int CreatedByUserID = -1;
            if (clsInternationalLicenseDataAccess.FindLicense(InternationalLicenseID,ref ApplicationID,ref DriverID,ref IssuedUsingLicenseID,ref IssuedDate,ref ExpirationDate,ref IsActive,ref CreatedByUserID))
                return new clsBusinessInternationalLicense(InternationalLicenseID,ApplicationID,DriverID,IssuedUsingLicenseID,IssuedDate,ExpirationDate,IsActive,CreatedByUserID);
            return null;
        }

        public static clsBusinessInternationalLicense FindByLocalLicenseID(int LicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int InternationalLicenseID = -1;
            DateTime IssuedDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;

            bool IsActive = false;

            int CreatedByUserID = -1;
            if (clsInternationalLicenseDataAccess.FindInternationalLicenseByLicenseID(LicenseID, ref InternationalLicenseID, ref ApplicationID, ref DriverID,  ref IssuedDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
                return new clsBusinessInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, LicenseID, IssuedDate, ExpirationDate, IsActive, CreatedByUserID);
            return null;
        }
        public static DataTable GetLicensesForDriver(int DriverID)
        {
            return clsInternationalLicenseDataAccess.GetInternationalLicensesForDriverID(DriverID);
        }
        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.Update:
                    return _UpdateInternationalLicense();


                case enMode.AddNew:
                    if (this._AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;

            }
            return false;
        }
    }
}

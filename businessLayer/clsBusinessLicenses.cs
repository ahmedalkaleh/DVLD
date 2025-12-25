using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace businessLayer
{
    public class clsBusinessLicenses
    {
        public int LicenseID {  get; set; }

        public int ApplicationID {  get; set; }

        public int DriverID { get; set; }

        public int LicenseClass {  get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string Notes { get; set; }

        public float PaidFees {  get; set; }

        public bool IsActive { get; set; }

        public enIssueReason IssueReason { get; set; }

        public int CreatedByUserID {  get; set; }

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;
        public clsBusinessLicenses()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClass = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            Notes = "";
            IsActive = false;
            PaidFees = 0;
            IssueReason = 0;
            CreatedByUserID = 0;
            Mode = enMode.AddNew;
        }
        private clsBusinessLicenses(int LicenseID, int ApplicationID, int DriverID,
            int LicenseClass, DateTime IssueDate, DateTime ExpirationDate,
            string Notes, bool IsActive, float PaidFees, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.IssueDate = IssueDate;
            this.CreatedByUserID = CreatedByUserID;
            this.Mode = enMode.Update;
        }

        public static DataTable GetLicensesForDriver(int DriverID)
        {
            return clsLicenseDataAccess.GetLicensesForDriverID(DriverID);
        }
        public static clsBusinessLicenses FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            int DriverID = -1;
            int LicenseClass = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate =DateTime.Now;
            string Notes = "";
            bool IsActive = false;
            float PaidFees = 0;
            int IssueReason = 0;
            int CreatedByUserID = -1;

            if (clsLicenseDataAccess.FindLicenseByApplicationID(ApplicationID, ref LicenseID, ref DriverID,
            ref LicenseClass, ref IssueDate, ref ExpirationDate,
            ref Notes, ref IsActive, ref PaidFees, ref IssueReason,
            ref CreatedByUserID))
                return new clsBusinessLicenses(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, IsActive, PaidFees, (enIssueReason)IssueReason, CreatedByUserID);
            return null;
        }

        public static clsBusinessLicenses Find(int LicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int LicenseClass = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            bool IsActive = false;
            float PaidFees = 0;
            int IssueReason = 0;
            int CreatedByUserID = -1;

            if (clsLicenseDataAccess.FindLicense(LicenseID, ref ApplicationID, ref DriverID,
            ref LicenseClass, ref IssueDate, ref ExpirationDate,
            ref Notes, ref IsActive, ref PaidFees, ref IssueReason,
            ref CreatedByUserID))
                return new clsBusinessLicenses(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, IsActive, PaidFees, (enIssueReason)IssueReason, CreatedByUserID);
            return null;
        }
        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseDataAccess.AddNewLicense(ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.IsActive, this.PaidFees, (byte)this.IssueReason,this.CreatedByUserID);
            return this.LicenseID >= 0;

        }
        private bool _UpdateLicense()
        {
            return clsLicenseDataAccess.UpdateLicense(LicenseID,this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.IsActive, this.PaidFees, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (this.Mode)
            {
                case enMode.Update:
                    return _UpdateLicense();

                    

                case enMode.AddNew:
                    if (this._AddNewLicense())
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

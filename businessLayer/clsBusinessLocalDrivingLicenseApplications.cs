using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace businessLayer
{
    public class clsBusinessLocalDrivingLicenseApplications :clsBusinessApplications
    {

        public int LocalDrivingLicenseApplicationID {  get; set; }

        public int LicenseClassID {  get; set; }

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsBusinessLocalDrivingLicenseApplications() { 
        this.LicenseClassID = -1;
            this.LocalDrivingLicenseApplicationID = -1;
            
            this.ApplicationID = -1;
            this.ApplicationPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.Mode = enMode.AddNew;
        }
        private clsBusinessLocalDrivingLicenseApplications(int LocalDrivingLicenseApplicationID,
            int ApplicationID,int LicenseClassID,  int applicationPersonID,
            DateTime applicationDate, int applicationTypeID, enApplicationStatus applicationStatus, DateTime lastStatusTime,
            float paidFees, int createdByUserID)
        {
            this.LocalDrivingLicenseApplicationID= LocalDrivingLicenseApplicationID;
            this.ApplicationID= ApplicationID;
            this.LicenseClassID= LicenseClassID;
            this.ApplicationPersonID= applicationPersonID;
            this.ApplicationDate= applicationDate;  
            this.ApplicationTypeID= applicationTypeID;
            this.ApplicationStatus= applicationStatus;
            this.LastStatusDate= lastStatusTime;
            this.PaidFees= paidFees;
            this.CreatedByUserID= createdByUserID;
            this.Mode = enMode.Update;

        }
        public static DataTable GetAllApplications()
        {

            return clsLocalDrivingLicenseApplicationsDataAccess.GetAllApplications(); 
        }
        public bool IsLocalDrivingLicenseApplicationFound (int status){
            return clsLocalDrivingLicenseApplicationsDataAccess.IsLocalDrivingLicenseApplicationFound(this.ApplicationPersonID, this.LicenseClassID, status);
        }
        public bool _AddNewLocalDrivingLicenseApplication()
        {
            LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsDataAccess.AddNewLocalDrivingLicenseApplication(base.ApplicationID,this.LicenseClassID);

            return LocalDrivingLicenseApplicationID > 0;
        }
        public static bool DeleteLocalDrivingLicenseApplication(int ID)
        {
            clsBusinessLocalDrivingLicenseApplications Application = clsBusinessLocalDrivingLicenseApplications.FindLocalDrivingLicenseApplicationByID(ID);

            if (!clsLocalDrivingLicenseApplicationsDataAccess.DeleteLocalDrivingLicenseApplication(ID))
                return false;
            return clsBusinessApplications.DeleteApplication(Application.ApplicationID);
        }
        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID, ApplicationID, this.LicenseClassID);
        }
        public static clsBusinessLocalDrivingLicenseApplications FindLocalDrivingLicenseApplicationByID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1;
            int LicenseClassID = -1;
            if (!clsLocalDrivingLicenseApplicationsDataAccess.FindLocalDrivingLicenseApplicationByID(LocalDrivingLicenseApplicationID,ref ApplicationID,ref LicenseClassID))
                return null;
            clsBusinessApplications Application =
                clsBusinessApplications.FindApplicationByID(ApplicationID);
            return new clsBusinessLocalDrivingLicenseApplications(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID, Application.ApplicationPersonID, Application.ApplicationDate
                , Application.ApplicationTypeID, Application.ApplicationStatus, Application.LastStatusDate, Application.PaidFees, Application.CreatedByUserID);

            
            
            
            
            
            
            
            
        }
        public bool Save()
        {
            if (Mode == enMode.Update)
                base.Mode = clsBusinessApplications.enMode.Update;
            else
                base.Mode = clsBusinessApplications.enMode.AddNew;            
            if (!base.Save())
            {
                return false;
            }
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;
                default:
                    return this._UpdateLocalDrivingLicenseApplication();
                   

            }
            return false;
        }
    }
}

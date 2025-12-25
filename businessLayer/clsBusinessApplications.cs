using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Deployment.Internal;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public  class clsBusinessApplications
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };
        public int ApplicationID {  get; set; }

        public int ApplicationPersonID {  get; set; }

        public DateTime ApplicationDate { get; set; }

        public int ApplicationTypeID { get; set; }


        public enApplicationStatus ApplicationStatus {  get; set; }


        public DateTime LastStatusDate { get; set; }

        public float PaidFees {  get; set; }

        public int CreatedByUserID {  get; set; }

        public clsBusinessApplications()
        {
            this.ApplicationID = -1;
            this.ApplicationPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.Mode= enMode.AddNew;
        }
        private clsBusinessApplications(int  applicationID,int applicationPersonID,
            DateTime applicationDate,int applicationTypeID,enApplicationStatus applicationStatus,DateTime lastStatusTime,
            float paidFees,int createdByUserID)
        {
            this.ApplicationID = applicationID;
            this.ApplicationPersonID = applicationPersonID;
            this.ApplicationDate = applicationDate;
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationStatus = applicationStatus;
            this.LastStatusDate = lastStatusTime;
            this.PaidFees= paidFees;
            this.CreatedByUserID = createdByUserID;
            this.Mode = enMode.Update;
        }
        public static clsBusinessApplications FindApplicationByID(int ApplicationID)
        {
            
            int ApplicationPersonID = -1;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = -1;
            int ApplicationStatus = -1;
            DateTime LastStatusDate = DateTime.Now;
            float PaidFees = 0;
            int CreatedByUserID = -1;
           if (clsApplicationsDataAccess.FindApplicationByID(ApplicationID,ref ApplicationPersonID,ref ApplicationDate,ref ApplicationTypeID, ref  ApplicationStatus,ref LastStatusDate,ref PaidFees,ref CreatedByUserID))
                return new clsBusinessApplications(ApplicationID,ApplicationPersonID,ApplicationDate,ApplicationTypeID,(enApplicationStatus) ApplicationStatus,LastStatusDate,PaidFees,CreatedByUserID);
           return null;
        }
        public static bool DeleteApplication(int ID)
        {
            return clsApplicationsDataAccess.DeleteApplication(ID); 
        }
        private bool _AddNewApplication()
        {
            this.ApplicationID=clsApplicationsDataAccess.AddNewApplication(this.ApplicationPersonID
                ,this.ApplicationDate,this.ApplicationTypeID,(byte)this.ApplicationStatus,this.LastStatusDate,this.PaidFees,this.CreatedByUserID);
            return (this.ApplicationID > 0);
        }
        private bool _UpdateApplication()
        {
            return clsApplicationsDataAccess.UpdateApplication(this.ApplicationID, this.ApplicationPersonID
                , this.ApplicationDate, this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (this._AddNewApplication())
                { Mode = enMode.Update; return true; }
                else return false;
                   



            }
            else return this._UpdateApplication();
            
        }
    }

    
}

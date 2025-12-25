using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public  class clsBusinessTestAppointments
    {
        public int TestAppointmentID {  get; set; }

        public int TestTypeID {  get; set; }

        public int LocalDrivingLicenseApplicationID { get; set; }

        public DateTime AppointmentDate { get; set; }

        public int CreatedByUserID {  get; set; }

        public float PaidFees {  get; set; }
        public bool IsLocked {  get; set; }

        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public clsBusinessTestAppointments() 
        {
            TestAppointmentID = 0;
            TestTypeID = 0;
            LocalDrivingLicenseApplicationID = 0;
            AppointmentDate = DateTime.Now;
            CreatedByUserID = 0;
            PaidFees = 0;
            enMode Mode = enMode.AddNew;
            IsLocked = true;
        }
        clsBusinessTestAppointments(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, int createdByUserID, float paidFees, bool isLocked)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            AppointmentDate = appointmentDate;
            CreatedByUserID = createdByUserID;
            PaidFees = paidFees;
            IsLocked = isLocked;
            Mode = enMode.Update;
        }

        public static DataTable GetAppointmentsForAppIDAndTypeID(int LocalDrivingLicenseApplicationID,int TypeID)
        {
            return clsTestAppointmentsDataAccess.GetAppointmentsForAppIDAndTypeID(LocalDrivingLicenseApplicationID, TypeID);
        }

        public static clsBusinessTestAppointments FindAppointment(int TestAppointmentID)
        {
            int testTypeID = 0;
            int localDrivingLicenseApplicationID = 0;
            DateTime appointmentDate=DateTime.Now;
            int createdByUserID=0; 
            float paidFees=0;
            bool isLocked = false;

            if (clsTestAppointmentsDataAccess.FindAppointment(TestAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref createdByUserID, ref paidFees, ref isLocked))
                return new clsBusinessTestAppointments(TestAppointmentID, testTypeID, localDrivingLicenseApplicationID, appointmentDate, createdByUserID, paidFees, isLocked);
            return null;

        }
        private bool _AddNewAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentsDataAccess.AddNewAppointment(TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked);
            return this.TestAppointmentID > 0;  
        }  
        private bool _UpdateAppointment()
        {
            return clsTestAppointmentsDataAccess.UpdateAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID,  IsLocked);
        }

        public bool Save()
        {
            if (this.Mode == enMode.AddNew)
            {
                if(_AddNewAppointment())
                {
                    this.Mode = enMode.Update;
                    return true;
                }
                else { return false; }
                
            }
            return this._UpdateAppointment();
        }
    }
}

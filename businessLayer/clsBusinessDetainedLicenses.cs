using DataAccessLayer;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsBusinessDetainedLicenses
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int DetainID {  get; set; }

        public int LicenseID { get; set;}

        public DateTime DetainDate { get; set; }

        public float FineFees { get; set; }

        public int CreateByUserID { get; set; }

        public bool IsReleased { get; set; }

        public DateTime ReleasedDate { get; set; }

        public int ReleasedByUserID { get; set; }

        public int ReleaseApplicationID { get; set; }

        public clsBusinessDetainedLicenses()
        {
            DetainID = -1;
            LicenseID = -1;
            FineFees = -1;
            CreateByUserID = -1;
            IsReleased = false;
            ReleasedDate = DateTime.Now;
            ReleaseApplicationID = -1;
            ReleasedByUserID = -1;
            DetainDate = DateTime.Now;
            Mode = enMode.AddNew;
        }

        private clsBusinessDetainedLicenses(int detainID, int licensesID, DateTime detainDate, float fineFees, int createByUserID, bool isReleased, DateTime releasedDate, int releasedByUserID, int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licensesID;
            DetainDate = detainDate;
            FineFees = fineFees;
            CreateByUserID = createByUserID;
            IsReleased = isReleased;
            ReleasedDate = releasedDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;
            Mode = enMode.Update;
        }

        public static clsBusinessDetainedLicenses Find(int DetainedID)
        {
            int LicenseID = -1;  DateTime DetainDate = DateTime.Now;
            float FineFees=0;  int CreatedByUserID=-1;
            bool IsReleased=false; DateTime ReleaseDate= DateTime.Now;
            int ReleasedByUserID=-1; int ReleaseApplicationID=-1;

            if(clsDetainedLicenseDataAccess.GetDetainedLicenseInfoByID(DetainedID,ref LicenseID,ref DetainDate,ref FineFees,ref CreatedByUserID,ref IsReleased,ref ReleaseDate,ref ReleasedByUserID,ref ReleaseApplicationID))
                return new clsBusinessDetainedLicenses(DetainedID, LicenseID, DetainDate, FineFees, CreatedByUserID,  IsReleased, ReleaseDate,ReleasedByUserID, ReleaseApplicationID);
            return null;
        }

        public static clsBusinessDetainedLicenses FindByLicenseID(int LicenseID)
        {
            int DetainID = -1; DateTime DetainDate = DateTime.Now;
            float FineFees = 0; int CreatedByUserID = -1;
            bool IsReleased = false; DateTime ReleaseDate = DateTime.Now;
            int ReleasedByUserID = -1; int ReleaseApplicationID = -1;

            if (clsDetainedLicenseDataAccess.GetDetainedLicenseInfoByLicenseID(LicenseID, ref DetainID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
                return new clsBusinessDetainedLicenses(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            return null;
        }


        public static DataTable GetAllDetainedLicense()
        {
            return clsDetainedLicenseDataAccess.GetAllDetainedLicenses();
        }

        private  bool _AddNewDetainedLicense()
        {
            this.DetainID = clsDetainedLicenseDataAccess.AddNewDetainedLicense(LicenseID, DetainDate, FineFees, CreateByUserID);
            return DetainID > 0;
        }
        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseDataAccess.UpdateDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreateByUserID);
        }

        public bool ReleaseDetainedLicense()
        {
            return clsDetainedLicenseDataAccess.ReleaseDetainedLicense(DetainID, ReleasedByUserID, ReleaseApplicationID);

        }

        public static bool IsLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseDataAccess.IsLicenseDetained(LicenseID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (this._AddNewDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return this._UpdateDetainedLicense();

            }
            return false;
        }



    }
}

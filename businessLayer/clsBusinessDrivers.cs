using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsBusinessDrivers
    {
        public int DriverID { get; set; }

        public int PersonID { get; set; }

        public int CreatedByUserID { get; set; }

        public DateTime CreatedDate { get; set; }

        public clsBusinessDrivers()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = DateTime.Now;
        }

        private clsBusinessDrivers(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
        }

        public static clsBusinessDrivers Find(int DriverID)
        {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedTime = DateTime.Now;

            if (clsDriversDataAccess.FindDriverByDriverID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedTime))
            {
                return new clsBusinessDrivers(DriverID, PersonID, CreatedByUserID, CreatedTime);
            }
            return null;
        }

        public static clsBusinessDrivers FindByPersonID(int PersonID)
        {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedTime = DateTime.Now;

            if (clsDriversDataAccess.FindDriverByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedTime))
            {
                return new clsBusinessDrivers(DriverID, PersonID, CreatedByUserID, CreatedTime);
            }
            return null;
        }

        public static DataTable GetAllDriver()
        {
            return clsDriversDataAccess.GetAllDrivers();
        }

        private bool _AddNewDriver()
        {
            DriverID = clsDriversDataAccess.AddNewDriver(PersonID, CreatedByUserID, CreatedDate);
            return DriverID > 0;
        }

        public bool Save()
        {
            return _AddNewDriver();
        }
    } 
}

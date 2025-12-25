using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsTests
    {
        public int TestID { get; set; }

        public int TestAppointmentID { get; set; }

        public bool TestResult { get; set; }

        public string Notes { get; set; }

        public int CreatedByUserID { get; set; }

        public int TestTypeID {  get; set; }
        public clsTests()
        {
            TestID = -1;
            TestAppointmentID = -1;
            TestResult = false;
            Notes = "";
            CreatedByUserID = -1;
            TestTypeID = -1;

        }
        private clsTests(int testID, int testAppointmentID, bool testResult, string notes, int createdByUserID,int testTypeID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestResult = testResult;
            Notes = notes;
            CreatedByUserID = createdByUserID;
            TestTypeID = testTypeID;
        }

        private bool _AddNewTest() { 
        this.TestID=clsTestsDataAccess.AddNewTest(this.TestAppointmentID,TestResult,Notes,CreatedByUserID); 
            return this.TestID > 0;
        }
        public bool Save()
        {
            return this._AddNewTest();
        }
        public static int FindFailedTrails(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsTestsDataAccess.FindFailedTrails(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public static clsTests FindLastPassedTestByldlAppID(int appID)
        {
            int TestID = -1;
            int TestAppointmentID = -1;
            bool TestResult = true;
            string Notes = "";
            int CreatedByUserID= -1;
            int TestTypeID = -1;

            if (clsTestsDataAccess.FindLastPassedTestByldlAppID(appID,ref TestID,ref TestAppointmentID,ref Notes,ref CreatedByUserID,ref TestTypeID))
                return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID, TestTypeID);
            return null;
        }
    }
}

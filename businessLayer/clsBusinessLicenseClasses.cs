using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsBusinessLicenseClasses
    {
        public int LicenseClassID {  get; set; }

        public string LicenseName { get; set; }

        public string ClassDescription { get; set; }

        public int MinimumAllowedAge {  get; set; }

        public int DefaultValidityLength { get; set;}

        public float ClassFees {  get; set; }
        clsBusinessLicenseClasses()
        {
            LicenseClassID = -1;

            LicenseName = "";

            ClassDescription = "";

            MinimumAllowedAge  = 0;

            DefaultValidityLength = 0;

            ClassFees = 0;
        }
        clsBusinessLicenseClasses(int licenseClassID, string licenseName, string classDescription, int minimumAllowedAge, int defaultValidityLength, float classFees)
        {
            LicenseClassID = licenseClassID;
            LicenseName = licenseName;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;
        }
        public static clsBusinessLicenseClasses Find(int licenseClassID)
        {
            string licenseName = "";
            string classDescription = "";
            int minimumAllowedAge = 0;
            int defaultValidityLength = 0;
            float classFees = 0;
            if (clsLicenseClassesDataAccess.Find(licenseClassID, ref licenseName, ref
                classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
                return new clsBusinessLicenseClasses(licenseClassID, licenseName, classDescription, minimumAllowedAge, defaultValidityLength, classFees);
            return null;

        }
        public static clsBusinessLicenseClasses FindByClassName(string licenseName)
        {
            
            int licenseClassID = 0;
            string classDescription = "";
            int minimumAllowedAge = 0;
            int defaultValidityLength = 0;
            float classFees = 0;
            if (clsLicenseClassesDataAccess.FindByLicenseName(ref licenseClassID,  licenseName, ref
                classDescription, ref minimumAllowedAge, ref defaultValidityLength, ref classFees))
                return new clsBusinessLicenseClasses(licenseClassID, licenseName, classDescription, minimumAllowedAge, defaultValidityLength, classFees);
            return null;

        }
        public static DataTable GetLicenseClassesPossible (int PersonID)
        {
            return clsLicenseClassesDataAccess.GetPossibleLicenseClasses(PersonID);
        }

        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassesDataAccess.GetAllLicenseClasses();
        }

    }
}

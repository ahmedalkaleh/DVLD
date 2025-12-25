using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsBusinessCountry
    {

        public int CountryID {  get; set; }
        public string CountryName { get; set; }

        private clsBusinessCountry(int CountryID,string CountryName) {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        
        }

        public static clsBusinessCountry FindCountryByCountryName(string CountryName)
        {

            int ID=-1;
            if (clsCountryDataAccess.GetCountryInfoByName(CountryName,ref ID))
            {
                return new clsBusinessCountry(ID,CountryName);
            }
            return null;

        }

        public static clsBusinessCountry GetCountryInfoByCountryID(int ID) {

            string CountryName = "";
            if (clsCountryDataAccess.GetCountryInfoByID(ref CountryName,ID))
                return new clsBusinessCountry(ID,CountryName);
            return null;
        }
        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        } 


    }
}

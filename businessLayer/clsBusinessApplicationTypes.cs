using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{

    public class clsBusinessApplicationTypes
    {

       public int ID {  get; set; }
        public string Title {  get; set; }

        public float Fees { get; set; }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsBusinessApplicationTypes() {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            this.Mode = enMode.AddNew;

        }
        private clsBusinessApplicationTypes(int ID, string title, float fees)
        {
            this.ID = ID;
            this.Title = title;
            this.Fees = fees;
            Mode = enMode.Update;
        }

        private bool _UpdateApplicationType()
        {
            return (clsApplicationTypesDataAccess.UpdateApplicationType(this.ID,this.Title,this.Fees));
        }

        public static clsBusinessApplicationTypes Find(int ID)
        {
            float Fees = 0;
            string Title = "";
            if (clsApplicationTypesDataAccess.FindApplicationByID(ID,ref Title,ref Fees)){
                return new clsBusinessApplicationTypes(ID,Title,Fees);

            }
            else
            {
                return null;
            }
        }
        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                return false;
            }
            return this._UpdateApplicationType();
        }
        
        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesDataAccess.GetAllApplicationTypes(); 
        }

    }
}

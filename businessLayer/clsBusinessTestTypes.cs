using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace businessLayer
{
    public class clsBusinessTestTypes
    {
        public int ID {  get; set; }
        public string Title {  get; set; }

        public string Description { get; set; }

        public float Fees { get; set; }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public clsBusinessTestTypes()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            this.Mode = enMode.AddNew;
            this.Description = "";
        }

        private clsBusinessTestTypes(int ID, string Title, string Description,float Fees)
        {

            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
            this.Mode = enMode.Update;
        }  

        private bool _UpdateTestType()
        {
            return (clsTestTypesDataAccess.UpdateTestType(this.ID, this.Title, this.Description, this.Fees));

        }
        public static clsBusinessTestTypes Find(int ID)
        {
            float Fees = 0;
            string Title = "";
            string Description = "";
            if(clsTestTypesDataAccess.FindTestByID(ID,ref Title,ref Description,ref Fees))
                return new clsBusinessTestTypes(ID, Title, Description, Fees);
            else return null;
        }
        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                return false; 
            }
            return this._UpdateTestType();

        }
public static DataTable GetAllTestTypes()
        {
            return clsTestTypesDataAccess.GetAllTestTypes();
        }
    }
}

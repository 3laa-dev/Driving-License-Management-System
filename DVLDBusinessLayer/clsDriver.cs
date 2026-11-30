using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsDriver
    {
        enMode Mode;
        public int DriverID { set; get; }
        public int PersonID { set; get; }
        public int CreatedByUserID { set; get; }
        public DateTime CreatedDate { set; get; }

        public Person Person { set; get; }

        public clsDriver() {
            this.DriverID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;    
            this.CreatedByUserID = -1;
            this.Person = null;

            this.Mode = enMode.AddNew;
        }
        private clsDriver(int DriverID , int PersonID , int CreatedByUserID , DateTime CreatedDate) {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID =  CreatedByUserID;
            this.CreatedDate = CreatedDate;
            this.Person = Person.Find(PersonID );

            this.Mode = enMode.Update;
        }
        public static DataTable GetAllDrivers() => DriversData.GetAllDrivers();

        public static clsDriver FindById(int DriverID) {
            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;
            return DriversData.GetDriverByID(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate) ?
                new clsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate) : null;

        }

        public static clsDriver FindByPersonId(int PersonID) {
            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreatedDate = DateTime.Now;
            return DriversData.GetDriverByPersonID(PersonID, ref DriverID, ref CreatedByUserID, ref CreatedDate) ?
                new clsDriver(DriverID, PersonID, CreatedByUserID, CreatedDate) : null;
        }

        private bool _CreateDriver() {
            this.DriverID = DriversData.CreateDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);
            return this.DriverID != -1;
        }

        private bool _UpdateDriver() { 
            return false;
        }

        public bool Save()
        {
            switch (this.Mode) { 
                case enMode.AddNew:
                    if (_CreateDriver()) {
                        this.Mode = enMode.Update;
                        return true;
                    }
                    return false;
                case enMode.Update:
                   return _UpdateDriver();
                default:
                    return false;
            }

        }
    }
}

using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsLicense
    {
        enMode Mode;
        public int ApplicationID { set; get; }
        public int DriverID { set; get; }
        public int LicenseClassID { set; get; }
        public int CreatedByUserID { set; get; }
        public DateTime IssueDate { set; get; }
        public DateTime ExpirationDate { set; get; }
        public string Notes { set; get; }
        public decimal PaidFees { set; get; }
        public bool isActive { set; get; }
        public int IssueReason { set; get; }

        public clsLicense() {
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID  = -1;
            this.CreatedByUserID  = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.isActive = false;
            this.IssueReason = 0;

            this.Mode = enMode.AddNew;
        }

        bool _CreateLicense() {
            this.LicenseClassID = LicensesData.CreateLisences(ApplicationID
           , DriverID
           , LicenseClassID
           , CreatedByUserID
           , IssueDate
           , ExpirationDate
           , Notes
           , PaidFees
           , isActive
           , IssueReason);

            return this.LicenseClassID != -1;
        }

        public bool Save() {
            switch (this.Mode)
            {
                case enMode.AddNew:
                    if (this._CreateLicense()) {
                        this.Mode = enMode.AddNew;
                        return true;
                    }
                    return false;
                case enMode.Update:
                    return false;
                default:
                    return false;
            }
        }
       
    }
}

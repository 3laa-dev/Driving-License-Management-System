using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsLicense
    {
        enMode Mode;
        public int LicenseID { set; get; }
        public int ApplicationID { set; get; }
        public int DriverID { set; get; }
        public int LicenseClassID { set; get; }
        public int CreatedByUserID { set; get; }
        public DateTime IssueDate { set; get; }
        public DateTime ExpirationDate { set; get; }
        public string Notes { set; get; }
        public decimal PaidFees { set; get; }
        public bool isActive { set; get; }
        public byte IssueReason { set; get; }

        public clsLicense() {
            this.LicenseID = -1;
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

        clsLicense (int LicenseID , int applicationID, int driverID, int licenseClassID, int createdByUserID, DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees, bool isActive, byte issueReason)
        {
            Mode = enMode.Update;
            this.LicenseID = LicenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClassID = licenseClassID;
            CreatedByUserID = createdByUserID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            this.isActive = isActive;
            IssueReason = issueReason;
        }
        public bool isExpired() { 
            return  DateTime.Now > this.ExpirationDate;
        }


        

        public static clsLicense FindByLicenseID(int LicenseID) {
            int ApplicationID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            int CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool isActive = false;
            byte IssueReason = 0;
            return LicensesData.GetLicenseByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClassID, ref CreatedByUserID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref isActive, ref IssueReason) ?
                new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, CreatedByUserID, IssueDate, ExpirationDate, Notes, PaidFees, isActive, IssueReason) : null ;
        }
        public static clsLicense FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            int CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool isActive = false;
            byte IssueReason = 0;
            return LicensesData.GetLicenseByApplicationID(ApplicationID, ref LicenseID, ref DriverID, ref LicenseClassID, ref CreatedByUserID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref isActive, ref IssueReason) ?
                new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, CreatedByUserID, IssueDate, ExpirationDate, Notes, PaidFees, isActive, IssueReason) : null;
        }
        public static clsLicense FindByLocalDrivingLicenseApplicationID(int ApplicationID)
        {
            int LicenseID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            int CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool isActive = false;
            byte IssueReason = 0;
            return LicensesData.GetLicenseByLocalDrivingLicenseApplicationID(ApplicationID, ref LicenseID, ref DriverID, ref LicenseClassID, ref CreatedByUserID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref isActive, ref IssueReason) ?
                new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, CreatedByUserID, IssueDate, ExpirationDate, Notes, PaidFees, isActive, IssueReason) : null;
        }
        bool _CreateLicense() {
            this.LicenseID = LicensesData.CreateLisences(ApplicationID
           , DriverID
           , LicenseClassID
           , CreatedByUserID
           , IssueDate
           , ExpirationDate
           , Notes
           , PaidFees
           , isActive
           , IssueReason);

            return this.LicenseID != -1;
        }

        bool _UpdateLicense() { 
            return LicensesData.UpdateLicenese(
            LicenseID
            ,ApplicationID
           , DriverID
           , LicenseClassID
           , CreatedByUserID
           , IssueDate
           , ExpirationDate
           , Notes
           , PaidFees
           , isActive
           , IssueReason);    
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
                    return _UpdateLicense();
                default:
                    return false;
            }
        }
        

        public static bool IsInternationalLicenseExistByLocalLicenseID(int LicenseID) => LicensesData.IsInternationalLicenseExistByLocalLicenseID(LicenseID);
    }
}

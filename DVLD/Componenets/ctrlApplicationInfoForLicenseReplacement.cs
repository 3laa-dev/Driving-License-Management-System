using DVLD.Auth;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Componenets
{
    public partial class ctrlApplicationInfoForLicenseReplacement : UserControl
    {
        public clsApplication NewApplication;
        public clsLicense NewLicense;
        clsApplicationType type;
        public ctrlApplicationInfoForLicenseReplacement()
        {
            InitializeComponent();
            NewLicense = null;
        }

        public void loadLicense(clsLicense license , int applicationTypeID) {
            clsApplication application = clsApplication.FindByID(license.ApplicationID);
            this.type = clsApplicationType.Find(applicationTypeID);

            NewApplication = new clsApplication();
            NewApplication.ApplicationPersonID = application.ApplicationPersonID;
            NewApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewApplication.ApplicationTypeID = applicationTypeID;
            NewApplication.ApplicationDate = DateTime.Now;
            NewApplication.ApplicationStatus = 1;
            NewApplication.LastStatusDate = DateTime.Now;
            NewApplication.PaidFees = type.Fees;

            clsLicenseClass lClass = clsLicenseClass.Find(license.LicenseClassID);
            this.NewLicense = new clsLicense();
            NewLicense.DriverID = license.DriverID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.Notes = license.Notes;
            //NewLicense.ApplicationID = NewApplication.ApplicationID;
            NewLicense.ExpirationDate = NewLicense.IssueDate.AddYears(lClass.DefaultValidityLength);
            NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewLicense.LicenseClassID = license.LicenseClassID;
            NewLicense.IssueReason = (applicationTypeID == 4) ? (byte)3 : (byte)4 ;
            NewLicense.isActive = true;
            NewLicense.PaidFees = lClass.ClassFees;
            NewLicense.Notes = license.Notes;

            lbApplicationDate.Text = NewApplication.ApplicationDate.ToString();
            lbApplicationFees.Text = NewApplication.PaidFees.ToString();
            lbOldLicenseID.Text = license.LicenseID.ToString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }
        public void refreshData()
        {
            lbID.Text = NewApplication.ApplicationID.ToString();
            lbLicenseID.Text = NewLicense.LicenseID.ToString();
        }

        public void refreshData(int ApplicationTypeID)
        {
            
            this.type = clsApplicationType.Find(ApplicationTypeID);
            if(NewLicense != null)NewLicense.IssueReason = (ApplicationTypeID == 4) ? (byte)3 : (byte)4;
        }


        private void ctrlApplicationInfoForLicenseReplacement_Load(object sender, EventArgs e)
        {

        }
    }
}

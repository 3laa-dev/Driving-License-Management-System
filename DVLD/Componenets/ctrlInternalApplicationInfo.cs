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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.Componenets
{
    public partial class ctrlInternalApplicationInfo : UserControl
    {
        public ctrlInternalApplicationInfo()
        {
            InitializeComponent();
        }

        public clsLicense NewLicense;
        public clsApplication NewApplication;

        public void reload() {
            lbID.Text = (NewApplication.ApplicationID == -1) ? "???" : NewApplication.ApplicationID.ToString();

            lbLicenseID.Text = (NewLicense.LicenseID == -1) ? "???" : NewLicense.LicenseID.ToString();
        }
        public void loadData(clsLicense license) {
            

            clsApplication application = clsApplication.FindByID(license.ApplicationID);

            

            this.NewApplication = new clsApplication();
            clsApplicationType AppType = clsApplicationType.Find(6);
            
            NewApplication.ApplicationPersonID = application.ApplicationPersonID;
            NewApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewApplication.ApplicationTypeID = 6;
            NewApplication.ApplicationDate =  DateTime.Now;
            NewApplication.ApplicationStatus = 1 ;
            NewApplication.LastStatusDate = DateTime.Now;
            NewApplication.PaidFees = AppType.Fees;

            this.NewLicense = new clsLicense();
            NewLicense.DriverID = license.DriverID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.Notes = license.Notes;
            //NewLicense.ApplicationID = NewApplication.ApplicationID;
            NewLicense.ExpirationDate = license.ExpirationDate;
            NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewLicense.LicenseClassID = license.LicenseClassID;
            NewLicense.IssueReason = license.IssueReason;
            NewLicense.isActive = true;
            NewLicense.IssueReason = 1;

            lbID.Text = (NewApplication.ApplicationID == -1)?"???": application.ApplicationID.ToString();
            lbApplicationDate.Text = NewApplication.ApplicationDate.ToString();
            lbIssueDate.Text =  NewLicense.IssueDate.ToString();
            lbFees.Text = NewApplication.PaidFees.ToString();
            lbLicenseID.Text = (NewLicense.LicenseID == -1)?"???": NewLicense.LicenseID.ToString();
            lbLocalLicenseID.Text = license.LicenseID.ToString();
            lbExpirationDate.Text = NewLicense.ExpirationDate.ToString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlInternalApplicationInfo_Load(object sender, EventArgs e)
        {

        }
    }
}

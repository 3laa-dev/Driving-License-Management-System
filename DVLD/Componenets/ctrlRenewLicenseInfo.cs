using DVLD.Auth;
using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD.Componenets
{
    public partial class ctrlRenewLicenseInfo : UserControl
    {
        public clsApplication NewApplication;
        public clsLicense NewLicense;
        public ctrlRenewLicenseInfo()
        {
            InitializeComponent();
        }
        public void loadData(clsLicense license) {
            clsApplication application = clsApplication.FindByID(license.ApplicationID);
            clsApplicationType type = clsApplicationType.Find(2);

            NewApplication = new clsApplication();
            NewApplication.ApplicationPersonID = application.ApplicationPersonID;
            NewApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            NewApplication.ApplicationTypeID = 2;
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
            NewLicense.IssueReason = 2;
            NewLicense.isActive = true;
            NewLicense.PaidFees = lClass.ClassFees;
          

            lbApplicationDate.Text = NewApplication.ApplicationDate.ToString();
            lbIssueDate.Text = NewLicense.IssueDate.ToString();
            lbApplicationFees.Text = NewApplication.PaidFees.ToString();
            lbLicenseFees.Text = NewLicense.PaidFees.ToString();
            lbTotalFees.Text = (NewApplication.PaidFees + NewLicense.PaidFees).ToString();
            lbOldLicenseID.Text = license.LicenseID.ToString();
            lbExpirationDate.Text = NewLicense.ExpirationDate.ToString();
            lbCreatedBy.Text = clsGlobal.CurrentUser.UserName;


        }

        public void refreshData() {
            lbID.Text = NewApplication.ApplicationID.ToString  ();
            lbLicenseID.Text = NewLicense.LicenseID.ToString();
        }
        private void ctrlRenewLicenseInfo_Load(object sender, EventArgs e)
        {

           

            



        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            NewLicense.Notes = textBox1.Text;
        }
    }
}

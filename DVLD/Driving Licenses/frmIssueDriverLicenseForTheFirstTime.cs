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

namespace DVLD.Driving_Licenses
{
    public partial class frmIssueDriverLicenseForTheFirstTime : Form
    {
        public delegate void RefreshHandler();
        clsLocalDrivingLicenseApplication _application;
        public event RefreshHandler refresh1; 
        public frmIssueDriverLicenseForTheFirstTime(clsLocalDrivingLicenseApplication application)
        {
            InitializeComponent();
            _application = application;
        }

        private void frmIssueDriverLicenseForTheFirstTime_Load(object sender, EventArgs e)
        {
            ctrlLocalDrivingLicesnseApplication1.loadLocalDrivingLiceseApplication(_application);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsLicense license = new clsLicense();
            clsDriver driver = clsDriver.FindByPersonId(_application.ApplicationPersonID);
            clsLicenseClass lClass = clsLicenseClass.Find(_application.LicenseClassID);
            if (driver == null)
            {
                driver = new clsDriver();

                driver.PersonID = _application.ApplicationPersonID;
                driver.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                driver.CreatedDate = DateTime.Now;

                if (!driver.Save())
                {
                    MessageBox.Show("License Issue Feiled, Can't Add The driver");
                }
            }
            

            license.ApplicationID = _application.ApplicationID;
            license.DriverID = driver.DriverID;
            license.ApplicationID = _application.ApplicationID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(lClass.DefaultValidityLength);
            license.Notes = textBox1.Text;
            license.PaidFees = lClass.ClassFees;
            license.isActive = true;
            license.IssueReason = 1 ;
            license.LicenseClassID = lClass.LicenseClassID;
            license.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (license.Save() ){
                MessageBox.Show("License Issue Successfully");
                _application.ApplicationStatus = 1;
                if (!_application.Save())
                {
                    MessageBox.Show("Application Complete Feiled");
                }
            }
            else {
                MessageBox.Show("License Issue Fieled");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            refresh1?.Invoke();
            this.Close();
        }
    }
}

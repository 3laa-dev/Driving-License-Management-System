using DVLDBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.International_License_Application
{
    public partial class frmInternationalLicenseApplication : Form
    {
        clsLicense _License;
        public frmInternationalLicenseApplication()
        {
            InitializeComponent();
            
        }

        private void frmInternationalLicenseApplication_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            if (ctrlInternalApplicationInfo1.NewApplication.Save())
                ctrlInternalApplicationInfo1.NewLicense.ApplicationID = ctrlInternalApplicationInfo1.NewApplication.ApplicationID;
                if (ctrlInternalApplicationInfo1.NewLicense.Save()) {
                ctrlInternalApplicationInfo1.reload();
                MessageBox.Show($"License Issued Successfully \n New License ID : {ctrlInternalApplicationInfo1.NewLicense.LicenseID}");
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ID;
            if (!int.TryParse(tbLicenseID.Text, out ID)) {
                tbLicenseID.Text = "";
                MessageBox.Show("ID Must Be A Number");
                return;
            }
            clsLicense license = clsLicense.FindByLicenseID(ID);
            if (license == null) {
                MessageBox.Show($"License Not Found For ID:{ID}");
                return;
            }
            if (license.LicenseClassID != 3) {
                MessageBox.Show("License Should To Be 3-Class");
                lbIssue.Enabled = false;
                groupBox1.Enabled = false;
            }

            if (!clsLicense.IsInternationalLicenseExistByLocalLicenseID(ID))
            {
                ctrlDrivingLicenseInfo1.LoadLicense(license);
                ctrlInternalApplicationInfo1.loadData(license);
            }
            else {
                MessageBox.Show("This Driver Already Has International Driving License");
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using DVLD.Componenets;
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

namespace DVLD.Applications
{
    public partial class frmRenewDrivingLicense : Form
    {
        public frmRenewDrivingLicense()
        {
            InitializeComponent();
        }
        bool _isExpired;
        clsLicense _License;
        private void button1_Click(object sender, EventArgs e)
        {
            
            int ID;
            if (!int.TryParse(tbLicenseID.Text, out ID))
            {
                tbLicenseID.Text = "";
                MessageBox.Show("ID Must Be A Number");
                return;
            }
            
            
            
            _License= clsLicense.FindByLicenseID(ID);
            if (_License == null)
            {
                MessageBox.Show($"License Not Found For ID:{ID}");
                return;
            }
            if (!_License.isExpired()) {
                MessageBox.Show($"You Cant Renew This License Becouse it unexpired");
                lbIssue.Enabled = false;
                
            }
            _isExpired = _License.isExpired();
            ctrlDrivingLicenseInfo1.LoadLicense(_License);
            ctrlRenewLicenseInfo1.loadData(_License);
            

            
            
        }

        private void lbIssue_Click(object sender, EventArgs e)
        {
            if(_isExpired)
                return;
            if (ctrlRenewLicenseInfo1.NewApplication.Save())
                ctrlRenewLicenseInfo1.NewLicense.ApplicationID = ctrlRenewLicenseInfo1.NewApplication.ApplicationID;
            if (ctrlRenewLicenseInfo1.NewLicense.Save())
            {
                ctrlRenewLicenseInfo1.refreshData();
                MessageBox.Show($"License Renewed Successfully \n New License ID : {ctrlRenewLicenseInfo1.NewLicense.LicenseID}");
            }
            _License.isActive = false;
            _License.Save();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

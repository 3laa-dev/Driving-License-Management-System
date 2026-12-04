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

namespace DVLD.Applications.Replacement_for_damaged_or_loss_license
{
    public partial class frmReplacemintForDamagedOrLossLicense : Form
    {
        enum enState {Damaged = 4 , Lost = 3}
        clsLicense _License;
        enState _State = enState.Damaged;
        bool _IsExpired, _IsActive;

        public frmReplacemintForDamagedOrLossLicense()
        {
            InitializeComponent();
        }

        
        private void frmReplacemintForDamagedOrLossLicense_Load(object sender, EventArgs e)
        {

        }

        private void ctrlDrivingLicenseInfo1_Load(object sender, EventArgs e)
        {

        }

        private void lbIssue_Click(object sender, EventArgs e)
        {
            if (_IsExpired || !_IsActive)
                return;
            if (ctrlApplicationInfoForLicenseReplacement1.NewApplication.Save())
                ctrlApplicationInfoForLicenseReplacement1.NewLicense.ApplicationID = ctrlApplicationInfoForLicenseReplacement1.NewApplication.ApplicationID;
            if (ctrlApplicationInfoForLicenseReplacement1.NewLicense.Save())
            {
                ctrlApplicationInfoForLicenseReplacement1.refreshData();
                MessageBox.Show($"License Renewed Successfully \n New License ID : {ctrlApplicationInfoForLicenseReplacement1.NewLicense.LicenseID}");
            }
            _License.isActive = false;
            _License.Save();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            _State = enState.Damaged;
            ctrlApplicationInfoForLicenseReplacement1.refreshData((int)_State);
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            _State = enState.Lost;
            ctrlApplicationInfoForLicenseReplacement1.refreshData((int)_State);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ID;
            if (!int.TryParse(tbLicenseID.Text, out ID))
            {
                tbLicenseID.Text = "";
                MessageBox.Show("ID Must Be A Number");
                return;
            }



            _License = clsLicense.FindByLicenseID(ID);
            if (_License == null)
            {
                MessageBox.Show($"License Not Found For ID:{ID}");
                return;
            }
            
            if (!_License.isActive )
            {
                MessageBox.Show($"You Cant Replace This License Becouse it isn't Active");
                lbIssue.Enabled = false;
                

            }else if (_License.isExpired() )
            {
                MessageBox.Show($"You Cant Replace This License Becouse it Expired");
                lbIssue.Enabled = false;

            }
            _IsExpired = _License.isExpired();
            _IsActive = _License.isActive;
            ctrlDrivingLicenseInfo1.LoadLicense(_License);
            ctrlApplicationInfoForLicenseReplacement1.loadLicense(_License , (int)(_State));
        }
    }
}

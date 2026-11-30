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
    public partial class frmDrivingLicenseInfo : Form
    {
        clsLicense _License;
        public frmDrivingLicenseInfo(clsLicense License)
        {
            InitializeComponent();
            _License = License;
        }

        private void frmDrivingLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseInfo1.LoadLicense(_License);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

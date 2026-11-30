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

namespace DVLD.Applications.International_License_Application
{
    public partial class frmInternationalLicenseApplication : Form
    {
        clsLicense _License;
        public frmInternationalLicenseApplication(clsLicense license)
        {
            InitializeComponent();
            _License = license;
        }

        private void frmInternationalLicenseApplication_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            clsLicense InternationalLicense = new clsLicense();
            
        }
    }
}

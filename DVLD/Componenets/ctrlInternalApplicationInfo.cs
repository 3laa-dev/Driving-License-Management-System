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
    public partial class ctrlInternalApplicationInfo : UserControl
    {
        public ctrlInternalApplicationInfo()
        {
            InitializeComponent();
        }

        public void loadData(clsApplication application  ,clsLicense LocalLicense , clsLicense license) { 
            lbID.Text = application.ApplicationID.ToString();
            lbApplicationDate.Text = application.ApplicationDate.ToString();
            lbIssueDate.Text = license.IssueDate.ToString();
            lbFees.Text = application.PaidFees.ToString();
            lbLicenseID.Text = license.LicenseID.ToString();
            lbLocalLicenseID.Text = LocalLicense.LicenseID.ToString();
            lbExpirationDate.Text = license.ExpirationDate.ToString();
            lbCreatedBy.Text  = LocalLicense.CreatedByUserID.ToString();
        }

    }
}

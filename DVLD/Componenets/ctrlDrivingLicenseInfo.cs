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
    public partial class ctrlDrivingLicenseInfo : UserControl
    {
        public ctrlDrivingLicenseInfo()
        {
            InitializeComponent();
        }

        public void LoadLicense(clsLicense license) {
            clsLicenseClass lClass = clsLicenseClass.Find(license.LicenseClassID);
            clsDriver lDriver = clsDriver.FindById(license.DriverID);

            lbClass.Text = lClass.ClassName;
            lbName.Text = lDriver.Person.FullName;
            lbLicenseID.Text = license.LicenseID.ToString();
            lnNationalNo.Text = lDriver.Person.NationalNO;
            lbGender.Text = lDriver.Person.Gender;
            lbIssueDate.Text = license.IssueDate.ToString();
            lbIssueReason.Text = license.IssueReason.ToString();
            lbNotes.Text = license.Notes.ToString();

            lbIsActive.Text = (license.isActive) ? "Yes" : "No";
            lbDateOfBirth.Text = lDriver.Person.DateOfBirth.ToString();
            lbExpirationDate.Text = license.ExpirationDate.ToString();
            lbDriverID.Text = license.DriverID.ToString();
            lbIsDetained.Text = "No";

            if (lDriver.Person.ImagePath != null && lDriver.Person.ImagePath != "")
            {
                pbPersonImage.Image = Image.FromFile(lDriver.Person.ImagePath);
            }

        }

        private void ctrlDrivingLicenseInfo_Load(object sender, EventArgs e)
        {

        }
    }
}

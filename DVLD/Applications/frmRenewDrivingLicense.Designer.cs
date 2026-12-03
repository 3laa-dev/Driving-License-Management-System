namespace DVLD.Applications
{
    partial class frmRenewDrivingLicense
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRenewDrivingLicense));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tbLicenseID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ctrlDrivingLicenseInfo1 = new DVLD.Componenets.ctrlDrivingLicenseInfo();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ctrlRenewLicenseInfo1 = new DVLD.Componenets.ctrlRenewLicenseInfo();
            this.button2 = new System.Windows.Forms.Button();
            this.lbIssue = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.tbLicenseID);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(737, 103);
            this.groupBox1.TabIndex = 143;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(506, 35);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(63, 50);
            this.button1.TabIndex = 58;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbLicenseID
            // 
            this.tbLicenseID.Font = new System.Drawing.Font("Tahoma", 11F);
            this.tbLicenseID.Location = new System.Drawing.Point(160, 44);
            this.tbLicenseID.Name = "tbLicenseID";
            this.tbLicenseID.Size = new System.Drawing.Size(312, 30);
            this.tbLicenseID.TabIndex = 57;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(6, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 23);
            this.label1.TabIndex = 56;
            this.label1.Text = "LicenseID:";
            // 
            // ctrlDrivingLicenseInfo1
            // 
            this.ctrlDrivingLicenseInfo1.Location = new System.Drawing.Point(12, 121);
            this.ctrlDrivingLicenseInfo1.Name = "ctrlDrivingLicenseInfo1";
            this.ctrlDrivingLicenseInfo1.Size = new System.Drawing.Size(1234, 371);
            this.ctrlDrivingLicenseInfo1.TabIndex = 144;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ctrlRenewLicenseInfo1);
            this.groupBox2.Location = new System.Drawing.Point(22, 472);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1013, 334);
            this.groupBox2.TabIndex = 145;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Application New License Info";
            // 
            // ctrlRenewLicenseInfo1
            // 
            this.ctrlRenewLicenseInfo1.Location = new System.Drawing.Point(6, 23);
            this.ctrlRenewLicenseInfo1.Name = "ctrlRenewLicenseInfo1";
            this.ctrlRenewLicenseInfo1.Size = new System.Drawing.Size(893, 302);
            this.ctrlRenewLicenseInfo1.TabIndex = 146;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Tahoma", 11F);
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(736, 814);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 36);
            this.button2.TabIndex = 147;
            this.button2.Text = "Close";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lbIssue
            // 
            this.lbIssue.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lbIssue.Image = ((System.Drawing.Image)(resources.GetObject("lbIssue.Image")));
            this.lbIssue.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbIssue.Location = new System.Drawing.Point(893, 814);
            this.lbIssue.Name = "lbIssue";
            this.lbIssue.Size = new System.Drawing.Size(139, 36);
            this.lbIssue.TabIndex = 146;
            this.lbIssue.Text = "Issue";
            this.lbIssue.UseVisualStyleBackColor = true;
            this.lbIssue.Click += new System.EventHandler(this.lbIssue_Click);
            // 
            // frmRenewDrivingLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 862);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.lbIssue);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.ctrlDrivingLicenseInfo1);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmRenewDrivingLicense";
            this.Text = "frmRenewDrivingLicense";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tbLicenseID;
        private System.Windows.Forms.Label label1;
        private Componenets.ctrlDrivingLicenseInfo ctrlDrivingLicenseInfo1;
        private System.Windows.Forms.GroupBox groupBox2;
        private Componenets.ctrlRenewLicenseInfo ctrlRenewLicenseInfo1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button lbIssue;
    }
}
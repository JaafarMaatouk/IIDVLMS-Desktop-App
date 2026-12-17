namespace DVLD_PresentationLayer._Arabic_Forms_.Applications.Local_Driving_Licenses
{
    partial class frmLocalDrivingLicenseApplicationInfo_AR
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
            this.ctrlDrivingLicenseApplicationInfo_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.Applications.Local_Driving_Licenses.ctrlDrivingLicenseApplicationInfo_AR();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo_AR1
            // 
            this.ctrlDrivingLicenseApplicationInfo_AR1.Location = new System.Drawing.Point(12, 3);
            this.ctrlDrivingLicenseApplicationInfo_AR1.Name = "ctrlDrivingLicenseApplicationInfo_AR1";
            this.ctrlDrivingLicenseApplicationInfo_AR1.Size = new System.Drawing.Size(1015, 390);
            this.ctrlDrivingLicenseApplicationInfo_AR1.TabIndex = 0;
            this.ctrlDrivingLicenseApplicationInfo_AR1.Load += new System.EventHandler(this.ctrlDrivingLicenseApplicationInfo_AR1_Load);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(894, 387);
            this.btnClose.Name = "btnClose";
            this.btnClose.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnClose.Size = new System.Drawing.Size(104, 46);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmLocalDrivingLicenseApplicationInfo_AR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1010, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlDrivingLicenseApplicationInfo_AR1);
            this.Name = "frmLocalDrivingLicenseApplicationInfo_AR";
            this.Load += new System.EventHandler(this.frmLocalDrivingLicenseApplicationInfo_AR_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlDrivingLicenseApplicationInfo_AR ctrlDrivingLicenseApplicationInfo_AR1;
        private System.Windows.Forms.Button btnClose;
    }
}
namespace DVLD_PresentationLayer._Arabic_Forms_.Licenses.Local_Licenses
{
    partial class frmShowPersonLicenseHistory_AR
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
            this.ctrlPersonCardWithFilter_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.People.Controls.ctrlPersonCardWithFilter_AR();
            this.ctrlDriverLicenses_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.Licenses.Controls.ctrlDriverLicenses_AR();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlPersonCardWithFilter_AR1
            // 
            this.ctrlPersonCardWithFilter_AR1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter_AR1.Location = new System.Drawing.Point(18, -19);
            this.ctrlPersonCardWithFilter_AR1.Name = "ctrlPersonCardWithFilter_AR1";
            this.ctrlPersonCardWithFilter_AR1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter_AR1.Size = new System.Drawing.Size(1103, 483);
            this.ctrlPersonCardWithFilter_AR1.TabIndex = 0;
            // 
            // ctrlDriverLicenses_AR1
            // 
            this.ctrlDriverLicenses_AR1.Location = new System.Drawing.Point(24, 447);
            this.ctrlDriverLicenses_AR1.Name = "ctrlDriverLicenses_AR1";
            this.ctrlDriverLicenses_AR1.Size = new System.Drawing.Size(1084, 364);
            this.ctrlDriverLicenses_AR1.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(979, 805);
            this.btnClose.Name = "btnClose";
            this.btnClose.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnClose.Size = new System.Drawing.Size(104, 41);
            this.btnClose.TabIndex = 132;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowPersonLicenseHistory_AR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 858);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlDriverLicenses_AR1);
            this.Controls.Add(this.ctrlPersonCardWithFilter_AR1);
            this.Name = "frmShowPersonLicenseHistory_AR";
            this.Text = "frmShowPersonLicenseHistory_AR";
            this.Load += new System.EventHandler(this.frmShowPersonLicenseHistory_AR_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private People.Controls.ctrlPersonCardWithFilter_AR ctrlPersonCardWithFilter_AR1;
        private Licenses.Controls.ctrlDriverLicenses_AR ctrlDriverLicenses_AR1;
        private System.Windows.Forms.Button btnClose;
    }
}
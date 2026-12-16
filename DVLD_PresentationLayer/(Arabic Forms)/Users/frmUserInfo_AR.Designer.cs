namespace DVLD_PresentationLayer._Arabic_Forms_.Users
{
    partial class frmUserInfo_AR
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
            this.ctrlUserCard_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.Users.ctrlUserCard_AR();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlUserCard_AR1
            // 
            this.ctrlUserCard_AR1.Location = new System.Drawing.Point(0, 1);
            this.ctrlUserCard_AR1.Name = "ctrlUserCard_AR1";
            this.ctrlUserCard_AR1.Size = new System.Drawing.Size(1104, 528);
            this.ctrlUserCard_AR1.TabIndex = 0;
            this.ctrlUserCard_AR1.Load += new System.EventHandler(this.ctrlUserCard_AR1_Load);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(13, 494);
            this.btnClose.Name = "btnClose";
            this.btnClose.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnClose.Size = new System.Drawing.Size(114, 50);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmUserInfo_AR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 558);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlUserCard_AR1);
            this.Name = "frmUserInfo_AR";
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlUserCard_AR ctrlUserCard_AR1;
        private System.Windows.Forms.Button btnClose;
    }
}
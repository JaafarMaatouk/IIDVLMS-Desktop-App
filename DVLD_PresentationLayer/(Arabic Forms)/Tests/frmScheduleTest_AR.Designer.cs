namespace DVLD_PresentationLayer._Arabic_Forms_.Tests
{
    partial class frmScheduleTest_AR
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
            this.crlScheduleTest_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.Tests.Controls.crlScheduleTest_AR();
            this.btnClsoe = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // crlScheduleTest_AR1
            // 
            this.crlScheduleTest_AR1.Location = new System.Drawing.Point(12, -13);
            this.crlScheduleTest_AR1.Name = "crlScheduleTest_AR1";
            this.crlScheduleTest_AR1.Size = new System.Drawing.Size(693, 745);
            this.crlScheduleTest_AR1.TabIndex = 0;
            this.crlScheduleTest_AR1.TestTypeID = DVLD_BussnessLayer.clsTestType.enTestType.VisionTest;
            // 
            // btnClsoe
            // 
            this.btnClsoe.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClsoe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClsoe.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClsoe.Image = global::DVLD_PresentationLayer.Properties.Resources.Close_32;
            this.btnClsoe.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClsoe.Location = new System.Drawing.Point(315, 717);
            this.btnClsoe.Name = "btnClsoe";
            this.btnClsoe.Size = new System.Drawing.Size(110, 52);
            this.btnClsoe.TabIndex = 2;
            this.btnClsoe.Text = "إغلاق";
            this.btnClsoe.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClsoe.UseVisualStyleBackColor = false;
            this.btnClsoe.Click += new System.EventHandler(this.btnClsoe_Click);
            // 
            // frmScheduleTest_AR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(717, 776);
            this.Controls.Add(this.btnClsoe);
            this.Controls.Add(this.crlScheduleTest_AR1);
            this.Name = "frmScheduleTest_AR";
            this.Load += new System.EventHandler(this.frmScheduleTest_AR_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.crlScheduleTest_AR crlScheduleTest_AR1;
        private System.Windows.Forms.Button btnClsoe;
    }
}
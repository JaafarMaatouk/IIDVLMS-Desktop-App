namespace DVLD_PresentationLayer._Arabic_Forms_.People
{
    partial class frmFindPerson_AR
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ctrlPersonCardWithFilter_AR1 = new DVLD_PresentationLayer._Arabic_Forms_.People.Controls.ctrlPersonCardWithFilter_AR();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(977, 574);
            this.button1.Name = "button1";
            this.button1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.button1.Size = new System.Drawing.Size(104, 61);
            this.button1.TabIndex = 4;
            this.button1.Text = "إغلاق";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Urdu Typesetting", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(463, -2);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(175, 95);
            this.label1.TabIndex = 3;
            this.label1.Text = "ايجاد شخص";
            // 
            // ctrlPersonCardWithFilter_AR1
            // 
            this.ctrlPersonCardWithFilter_AR1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter_AR1.Location = new System.Drawing.Point(5, 82);
            this.ctrlPersonCardWithFilter_AR1.Name = "ctrlPersonCardWithFilter_AR1";
            this.ctrlPersonCardWithFilter_AR1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter_AR1.Size = new System.Drawing.Size(1103, 491);
            this.ctrlPersonCardWithFilter_AR1.TabIndex = 5;
            // 
            // frmFindPerson_AR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 655);
            this.Controls.Add(this.ctrlPersonCardWithFilter_AR1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "frmFindPerson_AR";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private Controls.ctrlPersonCardWithFilter_AR ctrlPersonCardWithFilter_AR1;
    }
}
namespace DVLD_Project
{
    partial class frmShowLicenseInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowLicenseInfo));
            this.lblTitle = new System.Windows.Forms.Label();
            this.pbLicense = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrDriverLicense1 = new DVLD_Project.ctrDriverLicenseInfo();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicense)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(266, 109);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(231, 29);
            this.lblTitle.TabIndex = 164;
            this.lblTitle.Text = "Driver License Info";
            // 
            // pbLicense
            // 
            this.pbLicense.BackgroundImage = global::DVLD_Project.Properties.Resources.LicenseView_400;
            this.pbLicense.Image = ((System.Drawing.Image)(resources.GetObject("pbLicense.Image")));
            this.pbLicense.InitialImage = ((System.Drawing.Image)(resources.GetObject("pbLicense.InitialImage")));
            this.pbLicense.Location = new System.Drawing.Point(328, 12);
            this.pbLicense.Name = "pbLicense";
            this.pbLicense.Size = new System.Drawing.Size(100, 94);
            this.pbLicense.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbLicense.TabIndex = 165;
            this.pbLicense.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(645, 558);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(102, 33);
            this.btnClose.TabIndex = 176;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrDriverLicense1
            // 
            this.ctrDriverLicense1.Location = new System.Drawing.Point(26, 141);
            this.ctrDriverLicense1.Name = "ctrDriverLicense1";
            this.ctrDriverLicense1.Size = new System.Drawing.Size(838, 411);
            this.ctrDriverLicense1.TabIndex = 166;
            // 
            // frmShowLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 594);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrDriverLicense1);
            this.Controls.Add(this.pbLicense);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmShowLicenseInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmLicenseInfo";
            this.Load += new System.EventHandler(this.frmLicenseInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbLicense)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbLicense;
        private System.Windows.Forms.Label lblTitle;
        private ctrDriverLicenseInfo ctrDriverLicense1;
        private System.Windows.Forms.Button btnClose;
    }
}
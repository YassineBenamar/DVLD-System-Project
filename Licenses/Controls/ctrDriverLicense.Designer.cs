namespace DVLD_Project
{
    partial class ctrDriverLicense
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tcDriverLicenses = new System.Windows.Forms.TabControl();
            this.tpLocal = new System.Windows.Forms.TabPage();
            this.lblReccordsLocal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvAllLocallicenses = new System.Windows.Forms.DataGridView();
            this.cmsLocal = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.tpInternational = new System.Windows.Forms.TabPage();
            this.lblReccordsInter = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvAllInterLicenses = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.cmsInternational = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showInternationalInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            this.tcDriverLicenses.SuspendLayout();
            this.tpLocal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLocallicenses)).BeginInit();
            this.cmsLocal.SuspendLayout();
            this.tpInternational.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInterLicenses)).BeginInit();
            this.cmsInternational.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tcDriverLicenses);
            this.groupBox1.Location = new System.Drawing.Point(17, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1103, 356);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver Licenses";
            // 
            // tcDriverLicenses
            // 
            this.tcDriverLicenses.Controls.Add(this.tpLocal);
            this.tcDriverLicenses.Controls.Add(this.tpInternational);
            this.tcDriverLicenses.Location = new System.Drawing.Point(25, 32);
            this.tcDriverLicenses.Name = "tcDriverLicenses";
            this.tcDriverLicenses.SelectedIndex = 0;
            this.tcDriverLicenses.Size = new System.Drawing.Size(1072, 319);
            this.tcDriverLicenses.TabIndex = 0;
            // 
            // tpLocal
            // 
            this.tpLocal.Controls.Add(this.lblReccordsLocal);
            this.tpLocal.Controls.Add(this.label3);
            this.tpLocal.Controls.Add(this.dgvAllLocallicenses);
            this.tpLocal.Controls.Add(this.label1);
            this.tpLocal.Location = new System.Drawing.Point(4, 25);
            this.tpLocal.Name = "tpLocal";
            this.tpLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tpLocal.Size = new System.Drawing.Size(1064, 290);
            this.tpLocal.TabIndex = 0;
            this.tpLocal.Text = "Local";
            this.tpLocal.UseVisualStyleBackColor = true;
            // 
            // lblReccordsLocal
            // 
            this.lblReccordsLocal.AutoSize = true;
            this.lblReccordsLocal.Location = new System.Drawing.Point(112, 261);
            this.lblReccordsLocal.Name = "lblReccordsLocal";
            this.lblReccordsLocal.Size = new System.Drawing.Size(21, 16);
            this.lblReccordsLocal.TabIndex = 6;
            this.lblReccordsLocal.Text = "??";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 259);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "# Reccords:";
            // 
            // dgvAllLocallicenses
            // 
            this.dgvAllLocallicenses.AllowUserToAddRows = false;
            this.dgvAllLocallicenses.AllowUserToDeleteRows = false;
            this.dgvAllLocallicenses.AllowUserToOrderColumns = true;
            this.dgvAllLocallicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllLocallicenses.ContextMenuStrip = this.cmsLocal;
            this.dgvAllLocallicenses.Location = new System.Drawing.Point(6, 37);
            this.dgvAllLocallicenses.Name = "dgvAllLocallicenses";
            this.dgvAllLocallicenses.ReadOnly = true;
            this.dgvAllLocallicenses.RowHeadersWidth = 51;
            this.dgvAllLocallicenses.RowTemplate.Height = 24;
            this.dgvAllLocallicenses.Size = new System.Drawing.Size(1052, 219);
            this.dgvAllLocallicenses.TabIndex = 2;
            // 
            // cmsLocal
            // 
            this.cmsLocal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsLocal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseInfoToolStripMenuItem});
            this.cmsLocal.Name = "contextMenuStrip1";
            this.cmsLocal.Size = new System.Drawing.Size(197, 28);
            // 
            // showLicenseInfoToolStripMenuItem
            // 
            this.showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
            this.showLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.showLicenseInfoToolStripMenuItem.Text = "Show License Info";
            this.showLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(19, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Local License History:";
            // 
            // tpInternational
            // 
            this.tpInternational.Controls.Add(this.lblReccordsInter);
            this.tpInternational.Controls.Add(this.label5);
            this.tpInternational.Controls.Add(this.dgvAllInterLicenses);
            this.tpInternational.Controls.Add(this.label2);
            this.tpInternational.Location = new System.Drawing.Point(4, 25);
            this.tpInternational.Name = "tpInternational";
            this.tpInternational.Padding = new System.Windows.Forms.Padding(3);
            this.tpInternational.Size = new System.Drawing.Size(1064, 290);
            this.tpInternational.TabIndex = 1;
            this.tpInternational.Text = "International";
            this.tpInternational.UseVisualStyleBackColor = true;
            // 
            // lblReccordsInter
            // 
            this.lblReccordsInter.AutoSize = true;
            this.lblReccordsInter.Location = new System.Drawing.Point(122, 337);
            this.lblReccordsInter.Name = "lblReccordsInter";
            this.lblReccordsInter.Size = new System.Drawing.Size(21, 16);
            this.lblReccordsInter.TabIndex = 5;
            this.lblReccordsInter.Text = "??";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 335);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "# Reccords:";
            // 
            // dgvAllInterLicenses
            // 
            this.dgvAllInterLicenses.AllowUserToAddRows = false;
            this.dgvAllInterLicenses.AllowUserToDeleteRows = false;
            this.dgvAllInterLicenses.AllowUserToOrderColumns = true;
            this.dgvAllInterLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllInterLicenses.ContextMenuStrip = this.cmsInternational;
            this.dgvAllInterLicenses.Location = new System.Drawing.Point(19, 41);
            this.dgvAllInterLicenses.Name = "dgvAllInterLicenses";
            this.dgvAllInterLicenses.ReadOnly = true;
            this.dgvAllInterLicenses.RowHeadersWidth = 51;
            this.dgvAllInterLicenses.RowTemplate.Height = 24;
            this.dgvAllInterLicenses.Size = new System.Drawing.Size(1052, 291);
            this.dgvAllInterLicenses.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "International History:";
            // 
            // cmsInternational
            // 
            this.cmsInternational.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsInternational.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showInternationalInfoToolStripMenuItem});
            this.cmsInternational.Name = "cmsInternational";
            this.cmsInternational.Size = new System.Drawing.Size(233, 28);
            // 
            // showInternationalInfoToolStripMenuItem
            // 
            this.showInternationalInfoToolStripMenuItem.Name = "showInternationalInfoToolStripMenuItem";
            this.showInternationalInfoToolStripMenuItem.Size = new System.Drawing.Size(232, 24);
            this.showInternationalInfoToolStripMenuItem.Text = "Show International Info";
            this.showInternationalInfoToolStripMenuItem.Click += new System.EventHandler(this.showInternationalInfoToolStripMenuItem_Click);
            // 
            // ctrDriverLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrDriverLicense";
            this.Size = new System.Drawing.Size(1150, 358);
            this.Load += new System.EventHandler(this.ctrDriverLicense_Load);
            this.groupBox1.ResumeLayout(false);
            this.tcDriverLicenses.ResumeLayout(false);
            this.tpLocal.ResumeLayout(false);
            this.tpLocal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLocallicenses)).EndInit();
            this.cmsLocal.ResumeLayout(false);
            this.tpInternational.ResumeLayout(false);
            this.tpInternational.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllInterLicenses)).EndInit();
            this.cmsInternational.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tcDriverLicenses;
        private System.Windows.Forms.TabPage tpLocal;
        private System.Windows.Forms.TabPage tpInternational;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvAllInterLicenses;
        private System.Windows.Forms.DataGridView dgvAllLocallicenses;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblReccordsInter;
        private System.Windows.Forms.Label lblReccordsLocal;
        private System.Windows.Forms.ContextMenuStrip cmsLocal;
        private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsInternational;
        private System.Windows.Forms.ToolStripMenuItem showInternationalInfoToolStripMenuItem;
    }
}

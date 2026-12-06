namespace INFODBM_Finals
{
    partial class AdminDashboard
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
            this.components = new System.ComponentModel.Container();
            this.lblBuildings = new System.Windows.Forms.Label();
            this.pnlSDA = new System.Windows.Forms.Panel();
            this.btnEditSda = new System.Windows.Forms.Button();
            this.lblSdaCount = new System.Windows.Forms.Label();
            this.lblSlotsAvailable = new System.Windows.Forms.Label();
            this.lblSDA = new System.Windows.Forms.Label();
            this.pnlATRIUM = new System.Windows.Forms.Panel();
            this.btnEditAtrium = new System.Windows.Forms.Button();
            this.lblAtriumCount = new System.Windows.Forms.Label();
            this.lblSlotsAvailable2 = new System.Windows.Forms.Label();
            this.lblATRIUM = new System.Windows.Forms.Label();
            this.pnlAKIC = new System.Windows.Forms.Panel();
            this.btnEditAkic = new System.Windows.Forms.Button();
            this.lblAkicCount = new System.Windows.Forms.Label();
            this.lblSlotsAvailable3 = new System.Windows.Forms.Label();
            this.lblAKIC = new System.Windows.Forms.Label();
            this.profileDropdown = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnViewDrivers = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.headerControl1 = new INFODBM_Finals.HeaderControl();
            this.pnlSDA.SuspendLayout();
            this.pnlATRIUM.SuspendLayout();
            this.pnlAKIC.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBuildings
            // 
            this.lblBuildings.AutoSize = true;
            this.lblBuildings.Font = new System.Drawing.Font("Lucida Sans Unicode", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuildings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.lblBuildings.Location = new System.Drawing.Point(609, 21);
            this.lblBuildings.Name = "lblBuildings";
            this.lblBuildings.Size = new System.Drawing.Size(292, 61);
            this.lblBuildings.TabIndex = 0;
            this.lblBuildings.Text = "BUILDINGS";
            this.lblBuildings.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlSDA
            // 
            this.pnlSDA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.pnlSDA.Controls.Add(this.btnEditSda);
            this.pnlSDA.Controls.Add(this.lblSdaCount);
            this.pnlSDA.Controls.Add(this.lblSlotsAvailable);
            this.pnlSDA.Controls.Add(this.lblSDA);
            this.pnlSDA.Location = new System.Drawing.Point(69, 117);
            this.pnlSDA.Name = "pnlSDA";
            this.pnlSDA.Size = new System.Drawing.Size(382, 523);
            this.pnlSDA.TabIndex = 1;
            // 
            // btnEditSda
            // 
            this.btnEditSda.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditSda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnEditSda.Location = new System.Drawing.Point(133, 395);
            this.btnEditSda.Name = "btnEditSda";
            this.btnEditSda.Size = new System.Drawing.Size(111, 45);
            this.btnEditSda.TabIndex = 9;
            this.btnEditSda.Text = "EDIT";
            this.btnEditSda.UseVisualStyleBackColor = true;
            this.btnEditSda.Click += new System.EventHandler(this.btnEditSda_Click);
            // 
            // lblSdaCount
            // 
            this.lblSdaCount.BackColor = System.Drawing.Color.White;
            this.lblSdaCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSdaCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.lblSdaCount.Location = new System.Drawing.Point(31, 269);
            this.lblSdaCount.Name = "lblSdaCount";
            this.lblSdaCount.Size = new System.Drawing.Size(320, 39);
            this.lblSdaCount.TabIndex = 6;
            this.lblSdaCount.Text = "###";
            this.lblSdaCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSlotsAvailable
            // 
            this.lblSlotsAvailable.AutoSize = true;
            this.lblSlotsAvailable.BackColor = System.Drawing.Color.Transparent;
            this.lblSlotsAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotsAvailable.ForeColor = System.Drawing.Color.White;
            this.lblSlotsAvailable.Location = new System.Drawing.Point(34, 237);
            this.lblSlotsAvailable.Name = "lblSlotsAvailable";
            this.lblSlotsAvailable.Size = new System.Drawing.Size(124, 20);
            this.lblSlotsAvailable.TabIndex = 5;
            this.lblSlotsAvailable.Text = "Slots Available:";
            // 
            // lblSDA
            // 
            this.lblSDA.BackColor = System.Drawing.Color.Transparent;
            this.lblSDA.Font = new System.Drawing.Font("Lucida Sans Unicode", 25.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSDA.ForeColor = System.Drawing.Color.White;
            this.lblSDA.Location = new System.Drawing.Point(55, 82);
            this.lblSDA.Name = "lblSDA";
            this.lblSDA.Size = new System.Drawing.Size(278, 48);
            this.lblSDA.TabIndex = 4;
            this.lblSDA.Text = "SDA";
            this.lblSDA.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlATRIUM
            // 
            this.pnlATRIUM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.pnlATRIUM.Controls.Add(this.btnEditAtrium);
            this.pnlATRIUM.Controls.Add(this.lblAtriumCount);
            this.pnlATRIUM.Controls.Add(this.lblSlotsAvailable2);
            this.pnlATRIUM.Controls.Add(this.lblATRIUM);
            this.pnlATRIUM.Location = new System.Drawing.Point(569, 117);
            this.pnlATRIUM.Name = "pnlATRIUM";
            this.pnlATRIUM.Size = new System.Drawing.Size(382, 523);
            this.pnlATRIUM.TabIndex = 2;
            // 
            // btnEditAtrium
            // 
            this.btnEditAtrium.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditAtrium.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnEditAtrium.Location = new System.Drawing.Point(134, 395);
            this.btnEditAtrium.Name = "btnEditAtrium";
            this.btnEditAtrium.Size = new System.Drawing.Size(111, 45);
            this.btnEditAtrium.TabIndex = 8;
            this.btnEditAtrium.Text = "EDIT";
            this.btnEditAtrium.UseVisualStyleBackColor = true;
            this.btnEditAtrium.Click += new System.EventHandler(this.btnEditAtrium_Click);
            // 
            // lblAtriumCount
            // 
            this.lblAtriumCount.BackColor = System.Drawing.Color.White;
            this.lblAtriumCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtriumCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.lblAtriumCount.Location = new System.Drawing.Point(30, 269);
            this.lblAtriumCount.Name = "lblAtriumCount";
            this.lblAtriumCount.Size = new System.Drawing.Size(320, 39);
            this.lblAtriumCount.TabIndex = 7;
            this.lblAtriumCount.Text = "###";
            this.lblAtriumCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSlotsAvailable2
            // 
            this.lblSlotsAvailable2.AutoSize = true;
            this.lblSlotsAvailable2.BackColor = System.Drawing.Color.Transparent;
            this.lblSlotsAvailable2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotsAvailable2.ForeColor = System.Drawing.Color.White;
            this.lblSlotsAvailable2.Location = new System.Drawing.Point(22, 237);
            this.lblSlotsAvailable2.Name = "lblSlotsAvailable2";
            this.lblSlotsAvailable2.Size = new System.Drawing.Size(124, 20);
            this.lblSlotsAvailable2.TabIndex = 6;
            this.lblSlotsAvailable2.Text = "Slots Available:";
            // 
            // lblATRIUM
            // 
            this.lblATRIUM.BackColor = System.Drawing.Color.Transparent;
            this.lblATRIUM.Font = new System.Drawing.Font("Lucida Sans Unicode", 25.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblATRIUM.ForeColor = System.Drawing.Color.White;
            this.lblATRIUM.Location = new System.Drawing.Point(54, 82);
            this.lblATRIUM.Name = "lblATRIUM";
            this.lblATRIUM.Size = new System.Drawing.Size(278, 48);
            this.lblATRIUM.TabIndex = 5;
            this.lblATRIUM.Text = "ATRIUM";
            this.lblATRIUM.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlAKIC
            // 
            this.pnlAKIC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.pnlAKIC.Controls.Add(this.btnEditAkic);
            this.pnlAKIC.Controls.Add(this.lblAkicCount);
            this.pnlAKIC.Controls.Add(this.lblSlotsAvailable3);
            this.pnlAKIC.Controls.Add(this.lblAKIC);
            this.pnlAKIC.Location = new System.Drawing.Point(1055, 117);
            this.pnlAKIC.Name = "pnlAKIC";
            this.pnlAKIC.Size = new System.Drawing.Size(382, 523);
            this.pnlAKIC.TabIndex = 3;
            // 
            // btnEditAkic
            // 
            this.btnEditAkic.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditAkic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnEditAkic.Location = new System.Drawing.Point(140, 395);
            this.btnEditAkic.Name = "btnEditAkic";
            this.btnEditAkic.Size = new System.Drawing.Size(111, 45);
            this.btnEditAkic.TabIndex = 9;
            this.btnEditAkic.Text = "EDIT";
            this.btnEditAkic.UseVisualStyleBackColor = true;
            this.btnEditAkic.Click += new System.EventHandler(this.btnEditAkic_Click);
            // 
            // lblAkicCount
            // 
            this.lblAkicCount.BackColor = System.Drawing.Color.White;
            this.lblAkicCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAkicCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.lblAkicCount.Location = new System.Drawing.Point(30, 269);
            this.lblAkicCount.Name = "lblAkicCount";
            this.lblAkicCount.Size = new System.Drawing.Size(320, 39);
            this.lblAkicCount.TabIndex = 8;
            this.lblAkicCount.Text = "###";
            this.lblAkicCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSlotsAvailable3
            // 
            this.lblSlotsAvailable3.AutoSize = true;
            this.lblSlotsAvailable3.BackColor = System.Drawing.Color.Transparent;
            this.lblSlotsAvailable3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotsAvailable3.ForeColor = System.Drawing.Color.White;
            this.lblSlotsAvailable3.Location = new System.Drawing.Point(33, 237);
            this.lblSlotsAvailable3.Name = "lblSlotsAvailable3";
            this.lblSlotsAvailable3.Size = new System.Drawing.Size(124, 20);
            this.lblSlotsAvailable3.TabIndex = 7;
            this.lblSlotsAvailable3.Text = "Slots Available:";
            // 
            // lblAKIC
            // 
            this.lblAKIC.BackColor = System.Drawing.Color.Transparent;
            this.lblAKIC.Font = new System.Drawing.Font("Lucida Sans Unicode", 25.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAKIC.ForeColor = System.Drawing.Color.White;
            this.lblAKIC.Location = new System.Drawing.Point(56, 82);
            this.lblAKIC.Name = "lblAKIC";
            this.lblAKIC.Size = new System.Drawing.Size(278, 48);
            this.lblAKIC.TabIndex = 6;
            this.lblAKIC.Text = "AKIC";
            this.lblAKIC.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // profileDropdown
            // 
            this.profileDropdown.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.profileDropdown.Name = "profileDropdown";
            this.profileDropdown.Size = new System.Drawing.Size(61, 4);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(32, 19);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(32, 19);
            // 
            // btnViewDrivers
            // 
            this.btnViewDrivers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDrivers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnViewDrivers.Location = new System.Drawing.Point(661, 678);
            this.btnViewDrivers.Name = "btnViewDrivers";
            this.btnViewDrivers.Size = new System.Drawing.Size(189, 54);
            this.btnViewDrivers.TabIndex = 4;
            this.btnViewDrivers.Text = "View Drivers";
            this.btnViewDrivers.UseVisualStyleBackColor = true;
            this.btnViewDrivers.Click += new System.EventHandler(this.btnViewDrivers_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.Controls.Add(this.lblBuildings);
            this.panel1.Controls.Add(this.pnlSDA);
            this.panel1.Controls.Add(this.btnViewDrivers);
            this.panel1.Controls.Add(this.pnlATRIUM);
            this.panel1.Controls.Add(this.pnlAKIC);
            this.panel1.Location = new System.Drawing.Point(0, 61);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1513, 761);
            this.panel1.TabIndex = 9;
            // 
            // headerControl1
            // 
            this.headerControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(119)))), ((int)(((byte)(56)))));
            this.headerControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControl1.Location = new System.Drawing.Point(0, 0);
            this.headerControl1.Name = "headerControl1";
            this.headerControl1.Size = new System.Drawing.Size(1513, 60);
            this.headerControl1.TabIndex = 8;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1513, 821);
            this.Controls.Add(this.headerControl1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.pnlSDA.ResumeLayout(false);
            this.pnlSDA.PerformLayout();
            this.pnlATRIUM.ResumeLayout(false);
            this.pnlATRIUM.PerformLayout();
            this.pnlAKIC.ResumeLayout(false);
            this.pnlAKIC.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBuildings;
        private System.Windows.Forms.Panel pnlSDA;
        private System.Windows.Forms.Panel pnlATRIUM;
        private System.Windows.Forms.Panel pnlAKIC;
        private System.Windows.Forms.Label lblSDA;
        private System.Windows.Forms.Label lblATRIUM;
        private System.Windows.Forms.Label lblAKIC;
        private System.Windows.Forms.Label lblSdaCount;
        private System.Windows.Forms.Label lblSlotsAvailable;
        private System.Windows.Forms.Label lblSlotsAvailable2;
        private System.Windows.Forms.Label lblSlotsAvailable3;
        private System.Windows.Forms.Label lblAtriumCount;
        private System.Windows.Forms.Label lblAkicCount;
        private System.Windows.Forms.Button btnEditAtrium;
        private System.Windows.Forms.Button btnEditSda;
        private System.Windows.Forms.Button btnEditAkic;
        private System.Windows.Forms.ContextMenuStrip profileDropdown;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.Button btnViewDrivers;
        private HeaderControl headerControl1;
        private System.Windows.Forms.Panel panel1;
    }
}


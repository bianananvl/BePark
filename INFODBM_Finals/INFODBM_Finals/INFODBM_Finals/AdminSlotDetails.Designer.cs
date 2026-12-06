namespace INFODBM_Finals
{
    partial class AdminSlotDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSlotDetails));
            this.lblBuildingName = new System.Windows.Forms.Label();
            this.pnlListCard = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.txtSlotNumber = new System.Windows.Forms.TextBox();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.lblSlotNumber = new System.Windows.Forms.Label();
            this.lblUpdateSlot = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvGrid = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbBuilding = new System.Windows.Forms.ComboBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.lblSlotType = new System.Windows.Forms.Label();
            this.lblBuilding = new System.Windows.Forms.Label();
            this.lblInsertSlot = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvParkingLogs = new System.Windows.Forms.DataGridView();
            this.headerControl1 = new INFODBM_Finals.HeaderControl();
            this.pnlListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParkingLogs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBuildingName
            // 
            this.lblBuildingName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblBuildingName.Font = new System.Drawing.Font("Lucida Sans Unicode", 25.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuildingName.Location = new System.Drawing.Point(95, 70);
            this.lblBuildingName.Name = "lblBuildingName";
            this.lblBuildingName.Size = new System.Drawing.Size(1306, 82);
            this.lblBuildingName.TabIndex = 0;
            this.lblBuildingName.Text = "BUILDING NAME";
            this.lblBuildingName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlListCard
            // 
            this.pnlListCard.AutoScroll = true;
            this.pnlListCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.pnlListCard.Controls.Add(this.btnUpdate);
            this.pnlListCard.Controls.Add(this.txtPlateNumber);
            this.pnlListCard.Controls.Add(this.txtSlotNumber);
            this.pnlListCard.Controls.Add(this.lblPlateNumber);
            this.pnlListCard.Controls.Add(this.lblSlotNumber);
            this.pnlListCard.Controls.Add(this.lblUpdateSlot);
            this.pnlListCard.Location = new System.Drawing.Point(787, 45);
            this.pnlListCard.Name = "pnlListCard";
            this.pnlListCard.Size = new System.Drawing.Size(453, 223);
            this.pnlListCard.TabIndex = 4;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnUpdate.Location = new System.Drawing.Point(197, 168);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(107, 30);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPlateNumber.Location = new System.Drawing.Point(164, 118);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(265, 22);
            this.txtPlateNumber.TabIndex = 4;
            // 
            // txtSlotNumber
            // 
            this.txtSlotNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSlotNumber.Location = new System.Drawing.Point(164, 66);
            this.txtSlotNumber.Name = "txtSlotNumber";
            this.txtSlotNumber.Size = new System.Drawing.Size(265, 22);
            this.txtSlotNumber.TabIndex = 3;
            // 
            // lblPlateNumber
            // 
            this.lblPlateNumber.AutoSize = true;
            this.lblPlateNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlateNumber.ForeColor = System.Drawing.Color.White;
            this.lblPlateNumber.Location = new System.Drawing.Point(25, 120);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(116, 20);
            this.lblPlateNumber.TabIndex = 2;
            this.lblPlateNumber.Text = "Plate Number:";
            // 
            // lblSlotNumber
            // 
            this.lblSlotNumber.AutoSize = true;
            this.lblSlotNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotNumber.ForeColor = System.Drawing.Color.White;
            this.lblSlotNumber.Location = new System.Drawing.Point(25, 71);
            this.lblSlotNumber.Name = "lblSlotNumber";
            this.lblSlotNumber.Size = new System.Drawing.Size(107, 20);
            this.lblSlotNumber.TabIndex = 1;
            this.lblSlotNumber.Text = "Slot Number:";
            // 
            // lblUpdateSlot
            // 
            this.lblUpdateSlot.AutoSize = true;
            this.lblUpdateSlot.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateSlot.ForeColor = System.Drawing.Color.White;
            this.lblUpdateSlot.Location = new System.Drawing.Point(25, 18);
            this.lblUpdateSlot.Name = "lblUpdateSlot";
            this.lblUpdateSlot.Size = new System.Drawing.Size(221, 24);
            this.lblUpdateSlot.TabIndex = 0;
            this.lblUpdateSlot.Text = "Update Slot Availability";
            // 
            // btnBack
            // 
            this.btnBack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnBack.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBack.BackgroundImage")));
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(22, 87);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(48, 42);
            this.btnBack.TabIndex = 6;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvGrid
            // 
            this.dgvGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.dgvGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGrid.Location = new System.Drawing.Point(0, 0);
            this.dgvGrid.Name = "dgvGrid";
            this.dgvGrid.RowHeadersWidth = 51;
            this.dgvGrid.RowTemplate.Height = 24;
            this.dgvGrid.Size = new System.Drawing.Size(723, 705);
            this.dgvGrid.TabIndex = 11;
            this.dgvGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrid_CellClick);
            this.dgvGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrid_CellEndEdit);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(104, 155);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1311, 734);
            this.tabControl1.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.tabPage1.Controls.Add(this.btnDelete);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Controls.Add(this.dgvGrid);
            this.tabPage1.Controls.Add(this.pnlListCard);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1303, 705);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Active Slots";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(961, 599);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(156, 59);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "DELETE SLOT";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.panel1.Controls.Add(this.cmbBuilding);
            this.panel1.Controls.Add(this.cmbRole);
            this.panel1.Controls.Add(this.btnInsert);
            this.panel1.Controls.Add(this.lblSlotType);
            this.panel1.Controls.Add(this.lblBuilding);
            this.panel1.Controls.Add(this.lblInsertSlot);
            this.panel1.Location = new System.Drawing.Point(796, 335);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(453, 223);
            this.panel1.TabIndex = 6;
            // 
            // cmbBuilding
            // 
            this.cmbBuilding.FormattingEnabled = true;
            this.cmbBuilding.Items.AddRange(new object[] {
            "SDA",
            "ATRI",
            "AKIC"});
            this.cmbBuilding.Location = new System.Drawing.Point(155, 68);
            this.cmbBuilding.Name = "cmbBuilding";
            this.cmbBuilding.Size = new System.Drawing.Size(265, 24);
            this.cmbBuilding.TabIndex = 7;
            // 
            // cmbRole
            // 
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Student",
            "Faculty"});
            this.cmbRole.Location = new System.Drawing.Point(155, 118);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(265, 24);
            this.cmbRole.TabIndex = 6;
            // 
            // btnInsert
            // 
            this.btnInsert.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.btnInsert.Location = new System.Drawing.Point(188, 170);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(107, 30);
            this.btnInsert.TabIndex = 5;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // lblSlotType
            // 
            this.lblSlotType.AutoSize = true;
            this.lblSlotType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotType.ForeColor = System.Drawing.Color.White;
            this.lblSlotType.Location = new System.Drawing.Point(26, 122);
            this.lblSlotType.Name = "lblSlotType";
            this.lblSlotType.Size = new System.Drawing.Size(84, 20);
            this.lblSlotType.TabIndex = 2;
            this.lblSlotType.Text = "Slot Type:";
            // 
            // lblBuilding
            // 
            this.lblBuilding.AutoSize = true;
            this.lblBuilding.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuilding.ForeColor = System.Drawing.Color.White;
            this.lblBuilding.Location = new System.Drawing.Point(26, 72);
            this.lblBuilding.Name = "lblBuilding";
            this.lblBuilding.Size = new System.Drawing.Size(74, 20);
            this.lblBuilding.TabIndex = 1;
            this.lblBuilding.Text = "Building:";
            // 
            // lblInsertSlot
            // 
            this.lblInsertSlot.AutoSize = true;
            this.lblInsertSlot.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInsertSlot.ForeColor = System.Drawing.Color.White;
            this.lblInsertSlot.Location = new System.Drawing.Point(16, 22);
            this.lblInsertSlot.Name = "lblInsertSlot";
            this.lblInsertSlot.Size = new System.Drawing.Size(150, 24);
            this.lblInsertSlot.TabIndex = 0;
            this.lblInsertSlot.Text = "Insert New Slot";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvParkingLogs);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1303, 705);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Parking Logs";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvParkingLogs
            // 
            this.dgvParkingLogs.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.dgvParkingLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParkingLogs.Location = new System.Drawing.Point(2, 3);
            this.dgvParkingLogs.Name = "dgvParkingLogs";
            this.dgvParkingLogs.RowHeadersWidth = 51;
            this.dgvParkingLogs.RowTemplate.Height = 24;
            this.dgvParkingLogs.Size = new System.Drawing.Size(1301, 702);
            this.dgvParkingLogs.TabIndex = 0;
            // 
            // headerControl1
            // 
            this.headerControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(119)))), ((int)(((byte)(56)))));
            this.headerControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControl1.Location = new System.Drawing.Point(0, 0);
            this.headerControl1.Name = "headerControl1";
            this.headerControl1.Size = new System.Drawing.Size(1492, 60);
            this.headerControl1.TabIndex = 16;
            // 
            // AdminSlotDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1492, 927);
            this.Controls.Add(this.headerControl1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblBuildingName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "AdminSlotDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminSlotDetails";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminSlotDetails_Load);
            this.pnlListCard.ResumeLayout(false);
            this.pnlListCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrid)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParkingLogs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBuildingName;
        private System.Windows.Forms.Panel pnlListCard;
        private System.Windows.Forms.Label lblUpdateSlot;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvGrid;
        private System.Windows.Forms.Label lblSlotNumber;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.TextBox txtSlotNumber;
        private System.Windows.Forms.Label lblPlateNumber;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvParkingLogs;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Label lblSlotType;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.Label lblInsertSlot;
        private System.Windows.Forms.ComboBox cmbBuilding;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnDelete;
        private HeaderControl headerControl1;
    }
}
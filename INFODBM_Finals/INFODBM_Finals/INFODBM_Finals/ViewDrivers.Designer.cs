namespace INFODBM_Finals
{
    partial class ViewDrivers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewDrivers));
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvViewDrivers = new System.Windows.Forms.DataGridView();
            this.txtSearchDriver = new System.Windows.Forms.TextBox();
            this.headerControl1 = new INFODBM_Finals.HeaderControl();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewDrivers)).BeginInit();
            this.SuspendLayout();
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
            this.btnBack.TabIndex = 7;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvViewDrivers
            // 
            this.dgvViewDrivers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvViewDrivers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(50)))), ((int)(((byte)(41)))));
            this.dgvViewDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewDrivers.Location = new System.Drawing.Point(111, 161);
            this.dgvViewDrivers.Name = "dgvViewDrivers";
            this.dgvViewDrivers.RowHeadersWidth = 51;
            this.dgvViewDrivers.RowTemplate.Height = 24;
            this.dgvViewDrivers.Size = new System.Drawing.Size(1309, 687);
            this.dgvViewDrivers.TabIndex = 8;
            // 
            // txtSearchDriver
            // 
            this.txtSearchDriver.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSearchDriver.ForeColor = System.Drawing.Color.Silver;
            this.txtSearchDriver.Location = new System.Drawing.Point(111, 116);
            this.txtSearchDriver.Name = "txtSearchDriver";
            this.txtSearchDriver.Size = new System.Drawing.Size(312, 22);
            this.txtSearchDriver.TabIndex = 9;
            this.txtSearchDriver.Text = "Search Driver";
            this.txtSearchDriver.TextChanged += new System.EventHandler(this.txtSearchDriver_TextChanged);
            this.txtSearchDriver.Enter += new System.EventHandler(this.txtSearchDriver_Enter);
            this.txtSearchDriver.Leave += new System.EventHandler(this.txtSearchDriver_Leave);
            // 
            // headerControl1
            // 
            this.headerControl1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(119)))), ((int)(((byte)(56)))));
            this.headerControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerControl1.Location = new System.Drawing.Point(0, 0);
            this.headerControl1.Name = "headerControl1";
            this.headerControl1.Size = new System.Drawing.Size(1485, 60);
            this.headerControl1.TabIndex = 11;
            // 
            // ViewDrivers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1485, 900);
            this.Controls.Add(this.headerControl1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.txtSearchDriver);
            this.Controls.Add(this.dgvViewDrivers);
            this.Name = "ViewDrivers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ViewDrivers";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ViewDrivers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewDrivers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvViewDrivers;
        private System.Windows.Forms.TextBox txtSearchDriver;
        private HeaderControl headerControl1;
    }
}
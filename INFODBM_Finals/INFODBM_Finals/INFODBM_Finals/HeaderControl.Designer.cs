namespace INFODBM_Finals
{
    partial class HeaderControl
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnUserHeader = new System.Windows.Forms.Button();
            this.profileDropdown = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.profileDropdown.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblHeader.Font = new System.Drawing.Font("Ebrima", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(14, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(156, 60);
            this.lblHeader.TabIndex = 10;
            this.lblHeader.Text = "BePark";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Click += new System.EventHandler(this.lblHeader_Click);
            // 
            // btnUserHeader
            // 
            this.btnUserHeader.ContextMenuStrip = this.profileDropdown;
            this.btnUserHeader.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnUserHeader.FlatAppearance.BorderSize = 0;
            this.btnUserHeader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserHeader.ForeColor = System.Drawing.Color.White;
            this.btnUserHeader.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUserHeader.Location = new System.Drawing.Point(1087, 0);
            this.btnUserHeader.Name = "btnUserHeader";
            this.btnUserHeader.Size = new System.Drawing.Size(279, 60);
            this.btnUserHeader.TabIndex = 12;
            this.btnUserHeader.Text = "Username & Role";
            this.btnUserHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUserHeader.UseVisualStyleBackColor = true;
            this.btnUserHeader.Click += new System.EventHandler(this.btnUserHeader_Click);
            // 
            // profileDropdown
            // 
            this.profileDropdown.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.profileDropdown.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem2});
            this.profileDropdown.Name = "profileDropdown";
            this.profileDropdown.Size = new System.Drawing.Size(146, 52);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(145, 24);
            this.toolStripMenuItem1.Text = "My Profile";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(145, 24);
            this.toolStripMenuItem2.Text = "Log Out";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // HeaderControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(119)))), ((int)(((byte)(56)))));
            this.Controls.Add(this.btnUserHeader);
            this.Controls.Add(this.lblHeader);
            this.Name = "HeaderControl";
            this.Size = new System.Drawing.Size(1366, 60);
            this.profileDropdown.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnUserHeader;
        private System.Windows.Forms.ContextMenuStrip profileDropdown;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class ViewDrivers : Form
    {
        public string UserID { get; set; }
        public string UserRole { get; set; }
        public string UserEmail { get; set; }
        public ViewDrivers(string email, string role)
        {
            InitializeComponent();
            UserEmail = email;
            UserRole = role;
        }

        private void ViewDrivers_Load(object sender, EventArgs e)
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);

            dgvViewDrivers.ReadOnly = true;
            dgvViewDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViewDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadDriverData();
        }
        private void LoadDriverData()
        {
            using (var db = new ISINFOM_FinalsEntities())
            {
                dgvViewDrivers.DataSource = db.uspGetDriverProfile(null).ToList();
            }
            dgvViewDrivers.ClearSelection();
        }
        private void txtSearchDriver_Enter(object sender, EventArgs e)
        {
            if (txtSearchDriver.Text == "Search Driver")
            {
                txtSearchDriver.Text = "";
                txtSearchDriver.ForeColor = Color.Black;
            }
        }

        private void txtSearchDriver_Leave(object sender, EventArgs e)
        {
            if (txtSearchDriver.Text == "")
            {
                txtSearchDriver.Text = "Search Driver";
                txtSearchDriver.ForeColor = Color.Silver;
            }
        }

        private void txtSearchDriver_TextChanged(object sender, EventArgs e)
        {
            string searchText = (txtSearchDriver.Text == "Search Driver") ? "" : txtSearchDriver.Text.Trim();

            using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
            {
                dgvViewDrivers.DataSource = db.uspGetDriverProfile(searchText).ToList();
            }
            dgvViewDrivers.ClearSelection();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

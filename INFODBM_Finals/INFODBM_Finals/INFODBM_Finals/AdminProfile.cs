using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace INFODBM_Finals
{
    public partial class AdminProfile : Form
    {
        public string UserID { get; set; }
        public string UserRole { get; set; }
        public string UserEmail { get; set; }
        public AdminProfile(string adminId, string email, string role)
        {
            InitializeComponent();
            UserID = adminId;
            UserEmail = email;
            UserRole = role;
        }
        private void AdminProfile_Load(object sender, EventArgs e)
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);
            LoadBuildingsComboBox();
            LoadAdminData();
        }
        private void LoadBuildingsComboBox()
        {
            using (var db = new ISINFOM_FinalsEntities())
            {
                cmbAssignedBuilding.DataSource = db.Buildings
                    .Select(b => new { Code = b.Code.Trim(), b.Name })
                    .ToList();
                cmbAssignedBuilding.DisplayMember = "Code"; 
                cmbAssignedBuilding.ValueMember = "Code";
            }
        }
        private void LoadAdminData()
        {
            using (var db = new ISINFOM_FinalsEntities())
            {
                var admin = db.uspGetAdminProfile(UserID).FirstOrDefault();

                if (admin != null)
                {
                    lblAdminID.Text = admin.AdminID; 
                    txtLastName.Text = admin.LastName;
                    txtFirstName.Text = admin.FirstName;
                    cmbAssignedBuilding.SelectedValue = admin.AssignedBuilding?.Trim();
                    lblName.Text = $"{admin.FirstName} {admin.LastName}";
                }
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string assignedBuilding = cmbAssignedBuilding.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("First Name and Last Name cannot be empty.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new ISINFOM_FinalsEntities())
            {
                db.uspUpdateAdminProfile(UserID, firstName, lastName, assignedBuilding);

                MessageBox.Show("Profile updated successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            LoadAdminData();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

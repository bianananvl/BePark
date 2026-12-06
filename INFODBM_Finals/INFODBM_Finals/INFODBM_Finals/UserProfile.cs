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
    public partial class UserProfile : Form
    {
        public string DriverID { get; set; }
        public string UserEmail { get; set; }
        public string UserRole { get; set; }

        public UserProfile(string id)
        {
            InitializeComponent();
            DriverID = id;
            this.Load += new System.EventHandler(this.UserProfile_Load);
        }

        public UserProfile(string id, string email, string role)
        {
            InitializeComponent();
            DriverID = id;
            UserEmail = email;
            UserRole = role;

            this.Load += new System.EventHandler(this.UserProfile_Load);
        }

        private void UserProfile_Load(object sender, EventArgs e) => LoadProfileData();

        public void LoadProfileData()
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);
            if (string.IsNullOrEmpty(DriverID)) return;

            using (var db = new ISINFOM_FinalsEntities())
            {
                var profile = db.uspGetDriverProfile(DriverID).ToList();
                var user = profile.FirstOrDefault();

                if (user == null) return;

                lblIDNumber.Text = user.DriverID;
                lblEmail.Text = user.Email;
                txtLastName.Text = user.LastName;
                txtFirstName.Text = user.FirstName;
                txtContactNo.Text = user.ContactNumber;
                lblName.Text = $"{user.FirstName} {user.LastName}"; 
                lblRole.Text = user.Role.ToUpper();

                UserEmail = user.Email;
                UserRole = user.Role;

                if (headerControl1 != null)
                {
                    headerControl1.SetUserInfo(user.Email, user.Role);
                }
                dataGridView1.DataSource = profile
                        .Where(v => !string.IsNullOrEmpty(v.PlateNumber))
                        .Select(v => new { v.PlateNumber, v.VehicleType })
                        .ToList();
            }
        }
        private void btnHome_Click(object sender, EventArgs e) => this.Close();

        private void btnEditDrivers_Click_1(object sender, EventArgs e)
        {
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string contactNo = txtContactNo.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("First Name and Last Name cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new ISINFOM_FinalsEntities())
                {
                    db.uspUpdateProfile(DriverID, firstName, lastName, contactNo);

                    MessageBox.Show("Profile updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadProfileData(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddVehicles_Click_1(object sender, EventArgs e)
        {
            AddVehicles addForm = new AddVehicles(DriverID); 
            addForm.ShowDialog(this);
            LoadProfileData();
        }

        private void UserProfile_Load_1(object sender, EventArgs e)
        {

        }
    }
}

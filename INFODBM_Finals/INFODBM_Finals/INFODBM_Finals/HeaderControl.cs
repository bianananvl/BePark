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
    public partial class HeaderControl : UserControl
    {
        private string currentEmail;
        private string currentRole;
        public HeaderControl() => InitializeComponent();

        public void SetUserInfo(string email, string role)
        {
            currentEmail = email;
            currentRole = role;
            btnUserHeader.Text = $"{email}\n{role}";
        }
        private void btnUserHeader_Click(object sender, EventArgs e)
        {
            profileDropdown.Show(sender as Control, 0, ((Control)sender).Height);
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            if (currentForm == null || currentForm is UserProfile || currentForm is AdminProfile) return;

            // Use dynamic to safely grab properties from whatever form is active
            dynamic form = currentForm;
            string userId = "";
            string email = "";
            string role = "";

            try { userId = form.DriverID; } catch { }
            try { email = form.UserEmail; } catch { }
            try { role = form.UserRole; } catch { }

            // Route to the correct profile view based on the role
            if (!string.IsNullOrEmpty(role) && role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                using (var db = new ISINFOM_FinalsEntities())
                {
                    if (string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(email))
                    {
                        var accountId = db.Accounts.FirstOrDefault(a => a.Email == email)?.UserID;
                        if (accountId != null)
                        {
                            userId = accountId.ToString();
                        }
                    }

                    currentForm.Hide();
                    new AdminProfile(userId, email, role).ShowDialog();
                    currentForm.Show();
                }
            }
            else
            {
                currentForm.Hide();
                UserProfile profile = new UserProfile(userId, email, role);
                profile.ShowDialog();
                currentForm.Show();
            }
        }
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?",
                                          "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void lblHeader_Click(object sender, EventArgs e)
        {

            Form currentForm = this.FindForm();
            if (currentForm == null || currentForm is UserDashboard || currentForm is AdminDashboard)
            {
                return;
            }

            // 1. Find and show the dashboard first so the app never sees 0 visible forms
            Form dashboard = Application.OpenForms.Cast<Form>()
                .FirstOrDefault(f => f is AdminDashboard || f is UserDashboard);

            if (dashboard != null)
            {
                dashboard.Show();
                dashboard.BringToFront();
            }

            // 2. Queue the cleanup of all sub-forms safely via the message queue
            currentForm.BeginInvoke(new Action(() =>
            {
                foreach (Form frm in Application.OpenForms.Cast<Form>().ToList())
                {
                    if (!(frm is AdminDashboard || frm is UserDashboard))
                    {
                        try { frm.Close(); } catch { }
                    }
                }
            }));

            // 3. Close the current modal form normally
            currentForm.Close();
        }
    }
}
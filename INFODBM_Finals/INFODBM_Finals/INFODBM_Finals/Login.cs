using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INFODBM_Finals
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Email and Password.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new ISINFOM_FinalsEntities())
            {
                var user = db.uspLogin(email, password).FirstOrDefault();

                if (user != null)
                {
                    this.Hide();

                    if (user.Role == "Admin")
                    {
                        new AdminDashboard(email, user.Role).Show();
                    }
                    else
                    {
                        // Routes both Student AND Faculty to UserDashboard!
                        new UserDashboard(user.UserID.ToString(), user.Role, txtEmail.Text).Show();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Email or Password.", "Login Failed", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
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
    public partial class AdminDashboard : Form
    {
        public string UserID { get; set; }
        public string UserRole { get; set; }
        public string UserEmail { get; set; }
        public AdminDashboard() => InitializeComponent();

        public AdminDashboard(string email, string role)
        {
            InitializeComponent();
            UserEmail = email;
            UserRole = role;
        }
        public AdminDashboard(string userId, string email, string role)
        {
            InitializeComponent();
            UserID = userId;
            UserEmail = email;
            UserRole = role;
        }
        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);
            using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
            {
                var list = db.uspGetBuildingDashboard("Admin").ToList();

                lblSdaCount.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("SDA"))?.AvailableSlots.ToString();
                lblAtriumCount.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("ATRI"))?.AvailableSlots.ToString();
                lblAkicCount.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("AKIC"))?.AvailableSlots.ToString();
            }
        }

        private void btnEditSda_Click(object sender, EventArgs e)
        {
            AdminSlotDetails details = new AdminSlotDetails("SDA", "School of Design and Arts", UserEmail, UserRole);
            details.UserID = UserID;
            this.Hide();
            details.ShowDialog();
            this.Show();
            AdminDashboard_Load(sender, e);
        }

        private void btnEditAtrium_Click(object sender, EventArgs e)
        {
            AdminSlotDetails details = new AdminSlotDetails("ATRI", "Atrium", UserEmail, UserRole);
            details.UserID = UserID;
            this.Hide();
            details.ShowDialog();
            this.Show();
            AdminDashboard_Load(sender, e);
        }

        private void btnEditAkic_Click(object sender, EventArgs e)
        {
            AdminSlotDetails details = new AdminSlotDetails("AKIC", "Angelo King International Center", UserEmail, UserRole);
            details.UserID = UserID;
            this.Hide();
            details.ShowDialog();
            this.Show();
            AdminDashboard_Load(sender, e);
        }

        private void btnViewDrivers_Click(object sender, EventArgs e)
        {
            ViewDrivers driversForm = new ViewDrivers(UserEmail, UserRole);
            driversForm.UserID = UserID;
            this.Hide();
            driversForm.ShowDialog();
            this.Show();
            AdminDashboard_Load(sender, e);
        }
    }
}


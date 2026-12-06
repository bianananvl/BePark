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
    public partial class UserDashboard : Form
    {
        public string DriverID; 
        public string UserRole;  
        public string UserEmail;
        public UserDashboard(string driverId, string role, string email)
        {
            InitializeComponent();
            this.DriverID = driverId;
            this.UserRole = role;
            this.UserEmail = email;

            if (headerControl1 != null)
            {
                headerControl1.SetUserInfo(email, role);
            }
        }
        private void UserDashboard_Load(object sender, EventArgs e)
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);

            using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
            {
                var list = db.uspGetBuildingDashboard(UserRole).ToList();

                labelSDA.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("SDA"))?.AvailableSlots.ToString() ?? "0";
                labelAtri.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("ATRI"))?.AvailableSlots.ToString() ?? "0";
                labelAKIC.Text = list.FirstOrDefault(b => b.BuildingCode.Contains("AKIC"))?.AvailableSlots.ToString() ?? "0";
            }
        }
        private void btnViewAtrium_Click_1(object sender, EventArgs e)
        {
            UserSlotDetails parkingForm = new UserSlotDetails("ATRI", "Atrium", DriverID, UserRole, UserEmail);
            this.Hide();
            parkingForm.ShowDialog(this);
            this.Show();
            UserDashboard_Load(sender, e);
        }

        private void btnViewAkic_Click_1(object sender, EventArgs e)
        {
            UserSlotDetails parkingForm = new UserSlotDetails("AKIC", "Angelo King International Center", DriverID, UserRole, UserEmail);
            this.Hide();
            parkingForm.ShowDialog(this);
            this.Show();
            UserDashboard_Load(sender, e);
        }

        private void btnViewSDA_Click_1(object sender, EventArgs e)
        {
            UserSlotDetails parkingForm = new UserSlotDetails("SDA", "School of Design and Arts", DriverID, UserRole, UserEmail);
            this.Hide();
            parkingForm.ShowDialog(this);
            this.Show();
            UserDashboard_Load(sender, e);
        }
    }
}

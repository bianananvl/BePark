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
    public partial class UserSlotDetails : Form
    {
        private string buildingCode;
        private string buildingName;

        public string DriverID { get; set; }
        public string UserRole { get; set; }
        public string UserEmail { get; set; }

        public UserSlotDetails(string code, string name, string id, string role, string email)
        {
            InitializeComponent();
            buildingCode = code;
            buildingName = name;
            DriverID = id;
            UserRole = role;
            UserEmail = email;
        }

        private void BuildingParking_Load(object sender, EventArgs e)
        {
            headerControl1?.SetUserInfo(UserEmail, UserRole);
            lblBuilding.Text = buildingName;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadData();
        }

        private void LoadData()
        {
            using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
            {
                dataGridView1.DataSource = db.udfGetBuildingGrid(buildingCode, UserRole).ToList();
                dataGridView1.ClearSelection();

                if (dataGridView1.Columns["SlotType"] != null)
                {
                    dataGridView1.Columns["SlotType"].Visible = false;
                }
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}

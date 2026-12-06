using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace INFODBM_Finals
{
    public partial class AdminSlotDetails : Form
    {
        private string buildingCode;
        private string buildingName;
        public string UserID { get; set; }
        public string UserRole { get; set; }
        public string UserEmail { get; set; }
        public AdminSlotDetails(string code, string name, string email, string role)
        {
            InitializeComponent();
            buildingCode = code;
            buildingName = name;
            UserEmail = email;
            UserRole = role;

            headerControl1.SetUserInfo(email, role);
        }
        private void AdminSlotDetails_Load(object sender, EventArgs e)
        {
            lblBuildingName.Text = buildingName;

            dgvParkingLogs.ReadOnly = true;
            dgvParkingLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParkingLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadBuildingsDropdown();
            LoadData();
            LoadParkingLogs();
        }
        private void LoadBuildingsDropdown()
        {
            using (var db = new ISINFOM_FinalsEntities())
            {
                cmbBuilding.DataSource = db.Buildings
                    .Select(b => new { Code = b.Code.Trim(), b.Name })
                    .ToList();
                cmbBuilding.DisplayMember = "Code";
                cmbBuilding.ValueMember = "Code";

                cmbBuilding.SelectedValue = buildingCode?.Trim();
            }
        }
        private void LoadParkingLogs()
        {
            using (var db = new ISINFOM_FinalsEntities())
            {
                var buildingSlots = db.Slots
                .Where(s => s.Building == buildingCode)
                .Select(s => s.SlotID)
                .ToList();

                dgvParkingLogs.DataSource = db.ParkingLogs
                    .Where(l => buildingSlots.Contains(l.Slot))
                    .OrderByDescending(l => l.ParkingID)
                    .Select(l => new {
                        l.ParkingID,
                        l.Slot,
                        l.PlateNumber,
                        l.TimeIn,
                        l.TimeOut
                    })
                    .ToList();
            }
            dgvParkingLogs.ClearSelection();
        }
        private void LoadData()
        {
            using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
            {
                dgvGrid.DataSource = db.udfGetBuildingGrid(buildingCode, "Admin").ToList();
                dgvGrid.ClearSelection();
            }
            dgvGrid.ReadOnly = false;
            foreach (DataGridViewColumn col in dgvGrid.Columns)
            {
                col.ReadOnly = (col.Name != "PlateNumber");
            }
        }
        private void dgvGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvGrid.Columns[e.ColumnIndex].Name != "PlateNumber") return;

            var row = dgvGrid.Rows[e.RowIndex];
            string slotNumber = row.Cells["SlotNumber"].Value?.ToString().ToUpper();
            string rawPlate = row.Cells["PlateNumber"].Value?.ToString();
            string plateNumber = string.IsNullOrWhiteSpace(rawPlate) ? null : rawPlate.Trim().ToUpper();
            row.Cells["PlateNumber"].Value = plateNumber;

            try
            {
                using (var db = new ISINFOM_FinalsEntities())
                {
                    var ret = db.uspUpdateSlot(slotNumber, plateNumber, null, null).FirstOrDefault();

                    if (ret != null)
                    {
                        MessageBox.Show("Updated: \nSlot: " + ret.SlotNumber + "\nPlate Number: " + ret.PlateNumber,
                            "Update Slot", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadData();
                LoadParkingLogs();
            }
            catch 
            {
                MessageBox.Show("Unable to update slot", "Update Slot",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                LoadData();
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string slotNumber = txtSlotNumber.Text.Trim().ToUpper();
            string plateNumber = string.IsNullOrWhiteSpace(txtPlateNumber.Text) ? null : txtPlateNumber.Text.Trim();
            try
            {
                using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
                {
                    var ret = db.uspUpdateSlot(slotNumber, plateNumber, null, null).FirstOrDefault();

                    if (ret != null)
                    {
                        MessageBox.Show("Updated: \nSlot: " + ret.SlotNumber + "\nPlate Number: " + ret.PlateNumber,
                            "Update Slot", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        clearFields();
                        LoadData();
                        LoadParkingLogs();
                    }
                    else
                    {
                        MessageBox.Show("Unable to update the slot", "Update Slot",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Unable to update the slot", "Update Slot",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                LoadData();
            }
        }

        private void clearFields()
        {
            foreach (var item in tabControl1.Controls)
            {
                if (item.GetType() == typeof(TextBox))
                {
                    ((TextBox)item).Clear();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string building = cmbBuilding.SelectedValue?.ToString();
            string role = cmbRole.Text.Trim();

            try
            {
                using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
                {
                    var newSlot = db.uspInsertSlot(building, role).FirstOrDefault();

                    if (newSlot != null)
                    {
                        MessageBox.Show("Successfully created slot: " + newSlot.SlotNumber,
                            "Add Slot", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        clearFields();
                        LoadData();
                        LoadParkingLogs();
                    }
                    else
                    {
                        MessageBox.Show("Unable to create slot.", "Add Slot",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Unable to insert the slot", "Add Slot",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGrid.SelectedRows.Count > 0)
            {
                string slotNumber = dgvGrid.SelectedRows[0].Cells["SlotNumber"].Value.ToString();

                try
                {
                    using (ISINFOM_FinalsEntities db = new ISINFOM_FinalsEntities())
                    {
                        db.uspDeleteSlot(slotNumber);

                        MessageBox.Show("Successfully deleted slot: " + slotNumber,
                            "Delete Slot", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadData();
                        LoadParkingLogs();
                    }
                }
                catch
                {
                    MessageBox.Show("Unable to delete slot.", "Delete Slot",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a slot to delete.", "Delete Slot",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvGrid.Columns[e.ColumnIndex].Name == "IsAvailable")
            {
                string slotNumber = dgvGrid.Rows[e.RowIndex].Cells["SlotNumber"].Value.ToString();
                string plateNumber = dgvGrid.Rows[e.RowIndex].Cells["PlateNumber"].Value?.ToString();

                using (var db = new ISINFOM_FinalsEntities())
                {
                    var slot = db.Slots.FirstOrDefault(s => s.SlotNumber == slotNumber);
                    if (slot != null)
                    {
                        if (!slot.IsAvailable && !string.IsNullOrEmpty(plateNumber))
                        {
                            MessageBox.Show("Cannot set slot to available while a car is still parked.",
                                "Action Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            LoadData(); 
                            return;
                        }
                        slot.IsAvailable = !slot.IsAvailable;
                        db.SaveChanges();

                        LoadData();
                        LoadParkingLogs();
                    }
                }
            }
        }
    }
}

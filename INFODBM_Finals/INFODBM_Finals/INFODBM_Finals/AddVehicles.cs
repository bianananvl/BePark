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
    public partial class AddVehicles : Form
    {
        public string DriverID { get; set; }

        public AddVehicles(string id)
        {
            InitializeComponent();
            DriverID = id;

            lblDriversID.Text = id;
        }


        private void AddVehicles_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string plate = txtPlateNo.Text.Trim();
            string type = txtVehicleTyple.Text.Trim();

            if (string.IsNullOrEmpty(plate) || string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Please fill out all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new ISINFOM_FinalsEntities())
                {
                    db.uspInsertVehicle(DriverID, plate, type);
                }

                MessageBox.Show("Vehicle added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Failed to Add Vehicle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

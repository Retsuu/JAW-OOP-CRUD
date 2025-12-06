using JARSM.Model;
using JARSM.Repository;

namespace JARSM
{
    public partial class Form1 : Form
    {
        RepairRepository repo = new RepairRepository();
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = repo.GetAll();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            if (MessageBox.Show("Are you sure you want to delete this record?",
                                "Confirm Delete",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (repo.DeleteRecord(id))
                {
                    MessageBox.Show("Record deleted!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Failed to delete record.");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtName.Text = row.Cells["CustomerName"].Value.ToString();
                txtVehicleType.Text = row.Cells["VehicleType"].Value.ToString();
                txtIssues.Text = row.Cells["Issues"].Value.ToString();
                dtpSchedule.Value = Convert.ToDateTime(row.Cells["RepairSchedule"].Value);
                cmbPayment.Text = row.Cells["PaymentMethod"].Value.ToString();
                txtTotalAmount.Text = row.Cells["TotalAmount"].Value.ToString();
                cmbMechanic.Text = row.Cells["Mechanic"].Value.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var record = new RepairRecord
            {
                CustomerName = txtName.Text,
                VehicleType = txtVehicleType.Text,
                Issues = txtIssues.Text,
                RepairSchedule = dtpSchedule.Value,
                Address = txtAddress.Text,
                PaymentMethod = cmbPayment.Text,
                TotalAmount = decimal.TryParse(txtTotalAmount.Text, out decimal amount) ? amount : 0,
                Mechanic = cmbMechanic.Text
            };

            if (repo.AddRecord(record))
            {
                MessageBox.Show("Record added successfully!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Failed to add record.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);

            var record = new RepairRecord
            {
                Id = id,
                CustomerName = txtName.Text,
                VehicleType = txtVehicleType.Text,
                Issues = txtIssues.Text,
                RepairSchedule = dtpSchedule.Value,
                Address = txtAddress.Text,
                PaymentMethod = cmbPayment.Text,
                TotalAmount = decimal.TryParse(txtTotalAmount.Text, out decimal amount) ? amount : 0,
                Mechanic = cmbMechanic.Text
            };

            if (repo.UpdateRecord(record))
            {
                MessageBox.Show("Record updated successfully!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Failed to update record.");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
                return;
            }

            dataGridView1.DataSource = repo.Search(keyword);
        }
    }
}

using Assignment_10._3.Data;
using Assignment_10._3.Models;
using Assignment_10._3.Services;

namespace Assignment_10._3
{
    public partial class Form1 : Form
    {
        CRUD CRUD = new CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = CRUD.GetCars();
            btnSubmit.Enabled = false;
            btnUpdate.Enabled = false;
            foreach (var make in Records.context.Makes)
            {
                comboBox1.Items.Add(make.Name);
            }

        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            var iD = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            CRUD.DeleteCar(iD);
            dataGridView1.DataSource = CRUD.GetCars();
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            var id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            var car = CRUD.GetCarbyID(id);
            if (car != null)
            {
                txtCarID.Text = car.CarId;
                txtVIN.Text = car.VIN;
                txtModel.Text = car.Model;
                txtPrice.Text = car.Price.ToString();
                comboBox1.SelectedIndex = car.MakeID - 1;
                btnUpdate.Enabled = true;
                txtCarID.ReadOnly = true;
                btnSubmit.Enabled = false;
            }
            else
            {
                MessageBox.Show("Car not found.");
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            txtCarID.Text = Guid.NewGuid().ToString();
            txtCarID.ReadOnly = true;
            txtModel.Clear();
            txtVIN.Clear();
            txtPrice.Clear();
            comboBox1.SelectedIndex = -1;
            btnSubmit.Enabled = true;
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(Model.Text) && !string.IsNullOrEmpty(price.Text) && comboBox1.SelectedIndex != -1)
            {

                Cars car = new Cars
                {
                    CarId = txtCarID.Text,
                    VIN = txtVIN.Text,
                    MakeID = comboBox1.SelectedIndex + 1,
                    Model = txtModel.Text,
                    Price = Convert.ToDouble(txtPrice.Text)
                };
                CRUD.AddCar(car);
                dataGridView1.DataSource = CRUD.GetCars();
                btnSubmit.Enabled = false;
                txtCarID.ReadOnly = false;
            }
            else
            {
                MessageBox.Show("Please fill in all fields.");
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(Model.Text) && !string.IsNullOrEmpty(price.Text) && comboBox1.SelectedIndex != -1)
            {
                var id = txtCarID.Text;
                var CarToUpdate = CRUD.GetCarbyID(id);
                CarToUpdate.VIN = txtVIN.Text;
                CarToUpdate.Model = txtModel.Text;
                CarToUpdate.Price = double.Parse(txtPrice.Text);
                CarToUpdate.MakeID = comboBox1.SelectedIndex + 1;
                CRUD.UpdateCar(id, CarToUpdate);
                dataGridView1.DataSource = CRUD.GetCars();
                btnUpdate.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please fill in all fields.");
            }
        }
    }
}

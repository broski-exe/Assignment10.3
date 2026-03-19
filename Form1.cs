using Assignment10._3.Model;
using Assignment10._3.Services;

namespace Assignment10._3
{
    public partial class Form1 : Form
    {
        CRUD cRUD = new CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)

        {
            carGrid.DataSource = cRUD.GetAllCars();
            btnSubmit.Enabled = false;
            btnUpdate.Enabled = false;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtVIN.Clear();
            txtMake.Clear();
            txtModel.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            btnSubmit.Enabled = true;
            txtVIN.ReadOnly = false;

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(txtMake.Text)
                && !string.IsNullOrEmpty(txtModel.Text) && !string.IsNullOrEmpty(txtYear.Text)
                && !string.IsNullOrEmpty(txtPrice.Text))
            {
                Car newcar = new Car();

                newcar.VIN = txtVIN.Text;
                newcar.Make = txtMake.Text;
                newcar.Model = txtModel.Text;
                newcar.Year = int.Parse(txtYear.Text);
                newcar.Price = double.Parse(txtPrice.Text);
                cRUD.AddCar(newcar);
                carGrid.DataSource = cRUD.GetAllCars();
                btnSubmit.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please enter missing information!");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var VIN = (string)carGrid.CurrentRow.Cells["VIN"].Value;
            cRUD.DeleteCar(VIN);
            carGrid.DataSource = cRUD.GetAllCars();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            var VIN = (string)carGrid.CurrentRow.Cells["VIN"].Value;
            var car = cRUD.GetCar(VIN);

            if (car != null)
            {
                txtVIN.ReadOnly = true;
                txtVIN.Text = car.VIN;

                txtMake.Text = car.Make;
                txtModel.Text = car.Model;
                txtYear.Text = car.Year.ToString();
                txtPrice.Text = car.Price.ToString();
                btnUpdate.Enabled = true;
                btnSubmit.Enabled = false;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(txtMake.Text)
                && !string.IsNullOrEmpty(txtModel.Text) && !string.IsNullOrEmpty(txtYear.Text)
                && !string.IsNullOrEmpty(txtPrice.Text))
            {
                var carUpdate = cRUD.GetCar(txtVIN.Text);
                carUpdate.Make = txtMake.Text;
                carUpdate.Model = txtModel.Text;
                carUpdate.Year = int.Parse(txtYear.Text);
                carUpdate.Price = double.Parse(txtPrice.Text);

                cRUD.UpdateCars(txtVIN.Text, carUpdate);
                carGrid.DataSource = cRUD.GetAllCars();
                btnUpdate.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please enter information!");
            }
        }

        private void txtVIN_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            char c = '!';
            if (txtVIN.Text.Length != 5 || ContainsSymbolsAndCAPs(txtVIN.Text))
            {
                MessageBox.Show("Make sure VIN is 5 characters long and doesnt contain Symbols or lowercase!");
            }
        }

        private bool ContainsSymbolsAndCAPs(string vin)
        {
            
            if( vin.Any(x=>char.IsDigit(x)) && !vin.Any(x => char.IsLower(x)))
            {
                return false;
            }
            return true;
             

            
        }
    }
}

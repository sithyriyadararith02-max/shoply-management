using MongoDB.Driver;
using System;
using System.Windows.Forms;
using System.Linq;

namespace mart_management
{
    public partial class CustomerList : Form
    {
        MongoDBConnection db = new MongoDBConnection();

        public CustomerList()
        {
            InitializeComponent();
            data.CellClick += data_CellContentClick;
            data.MouseWheel += data_MouseWheel;

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.AutoGenerateColumns = true;

            LoadCustomers();
        }


        private void data_MouseWheel(object sender, MouseEventArgs e)
        {
            if (data.RowCount == 0) return;

            int current = data.FirstDisplayedScrollingRowIndex;
            if (current < 0) current = 0;

            int next = current - Math.Sign(e.Delta) * 3;   // 3 rows per wheel notch
            next = Math.Max(0, Math.Min(next, data.RowCount - 1));

            data.FirstDisplayedScrollingRowIndex = next;
        }
        private void LoadCustomers()
        {

            var customers = db.GetCustomers()
                              .Find(Builders<Customer>.Filter.Empty)
                              .ToList();

            data.DataSource = customers;
           
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeeList frm = new EmployeeList();
            frm.Show();
            this.Hide();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductList frm = new ProductList();
            frm.Show();
            this.Hide();
        }

        private void btNext_Click(object sender, EventArgs e)
        {
            EmployeeList next = new EmployeeList();
            next.Show();
            this.Hide();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Please enter an customer ID.");
                    return;
                }
                if (!int.TryParse(txtPoints.Text, out int points))
                {
                    MessageBox.Show("Please input all fields!.");
                    return;
                }
                bool exists = db.GetCustomers().
                    Find(x => x.customerId == txtID.Text.Trim()).Any();
                if (exists)
                {
                    MessageBox.Show("Customer is already exists.");
                    return;
                }



                Customer c = new Customer
                {
                    customerId = txtID.Text.Trim(),
                    name = txtCustomerName.Text,
                    gender = txtGender.Text,
                    phone = txtPhone.Text,
                    membershipType = txtMembership.Text,
                    points = points,
                    city = txtCity.Text,
                    lastVisit = txtLastVisit.Text
                };
                db.GetCustomers().InsertOne(c);   
                LoadCustomers();
                ClearFields();

                MessageBox.Show("Customer add successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (data.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer to delete.");
                    return;
                }

                Customer c = (Customer)data.CurrentRow.DataBoundItem;

                DialogResult result = MessageBox.Show(
                    "Delete customer " + c.name + "?",
                    "Confirm delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;

                db.GetCustomers().DeleteOne(
                    Builders<Customer>.Filter.Eq(x => x.customerId, c.customerId));

                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            data.ClearSelection();
        }
        private void ClearFields()
        {
            txtID.Clear();
            txtCustomerName.Clear();
            txtGender.Clear();
            txtPhone.Clear();
            txtMembership.Clear();
            txtPoints.Clear();
            txtCity.Clear();
            txtLastVisit.Clear();
            txtID.Focus();
            selectedId = null;
            txtID.ReadOnly = false;
        }
        string selectedId = null;
        private void btUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId == null)
                {
                    MessageBox.Show("Select a customer from the grid first.");
                    return;
                }

                string newId = txtID.Text.Trim();

                if (string.IsNullOrEmpty(newId))
                {
                    MessageBox.Show("Customer ID cannot be empty.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
                {
                    MessageBox.Show("Please enter the customer name.");
                    return;
                }

                if (!int.TryParse(txtPoints.Text.Trim(), out int points))
                {
                    MessageBox.Show("Points must be a number.");
                    return;
                }
                if (newId != selectedId)
                {
                    bool taken = db.GetCustomers()
                                   .Find(x => x.customerId == newId).Any();
                    if (taken)
                    {
                        MessageBox.Show("ID \"" + newId + "\" is already used by another customer.");
                        txtID.Focus();
                        txtID.SelectAll();
                        return;
                    }
                }

                var filter = Builders<Customer>.Filter.Eq(x => x.customerId, selectedId);

                var update = Builders<Customer>.Update
                    .Set(x => x.customerId, newId)
                    .Set(x => x.name, txtCustomerName.Text.Trim())
                    .Set(x => x.gender, txtGender.Text.Trim())
                    .Set(x => x.phone, txtPhone.Text.Trim())
                    .Set(x => x.membershipType, txtMembership.Text.Trim())
                    .Set(x => x.points, points)
                    .Set(x => x.city, txtCity.Text.Trim())
                    .Set(x => x.lastVisit, txtLastVisit.Text.Trim());

                var result = db.GetCustomers().UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show("Customer not found. Check that the ID matches the grid.");
                    return;
                }

                LoadCustomers();
                ClearFields();

                MessageBox.Show("Customer updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Customer c = (Customer)data.Rows[e.RowIndex].DataBoundItem;
            selectedId = c.customerId;  
            txtID.Text = c.customerId;
            txtID.Text = c.customerId;
            txtCustomerName.Text = c.name;
            txtGender.Text = c.gender;
            txtPhone.Text = c.phone;
            txtMembership.Text = c.membershipType;
            txtPoints.Text = c.points.ToString();
            txtCity.Text = c.city;
            txtLastVisit.Text = c.lastVisit;
            
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryList frm = new InventoryList();
            frm.Show();
            this.Hide();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SaleList frm = new SaleList();
            frm.Show();
            this.Hide();
        }

        private void btnSupplies_Click(object sender, EventArgs e)
        {
            SuppliesList frm = new SuppliesList();
            frm.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblCustomers_Click(object sender, EventArgs e)
        {

        }
       
    }
}
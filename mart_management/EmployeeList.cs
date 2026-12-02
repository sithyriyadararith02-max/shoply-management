using MongoDB.Driver;
using System;
using System.Windows.Forms;
using System.Linq;

namespace mart_management
{
    public partial class EmployeeList : Form
    {
        MongoDBConnection db = new MongoDBConnection();
        private Employees selectedEmp;

        public EmployeeList()
        {
            InitializeComponent();
            data.CellClick += data_CellContentClick;
            data.MouseWheel += data_MouseWheel;

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.ReadOnly = true;
            data.AutoGenerateColumns = true;

            LoadEmployees();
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

        private void LoadEmployees()
        {
            var employees = db.GetEmployees()
                              .Find(Builders<Employees>.Filter.Empty)
                              .ToList();

            data.DataSource = employees;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductList frm = new ProductList();
            frm.Show();
            this.Hide();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerList frm = new CustomerList();
            frm.Show();
            this.Hide();
        }

        private void btNext_Click(object sender, EventArgs e)
        {
            InventoryList frm = new InventoryList();
            frm.Show();
            this.Hide();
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

        private void btAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Please enter an employee ID.");
                    return;
                }

                if (!int.TryParse(txtSalary.Text, out int salary))
                {
                    MessageBox.Show("Salary must be a number.");
                    return;
                }

                bool exists = db.GetEmployees().Find(x => x.employeeId == txtID.Text.Trim()).Any();

                if (exists)
                {
                    MessageBox.Show("This employee already exists.");
                    return;
                }
                Employees emp = new Employees
                {
                    employeeId = txtID.Text,
                    name = txtEmployeeName.Text,
                    role = txtRole.Text,
                    gender = txtGender.Text,
                    phone = txtPhone.Text,
                    salary = salary,
                    shift = txtShift.Text,
                    status = txtStatus.Text
                };
                db.GetEmployees().InsertOne(emp);
                LoadEmployees();
                ClearFields();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ClearFields()
        {
            SelectedId = null;
            txtID.Clear();
            txtEmployeeName.Clear();
            txtRole.Clear();
            txtGender.Clear();
            txtPhone.Clear();
            txtSalary.Clear();
            txtShift.Clear();
            txtStatus.Clear();
            txtID.Focus();
        }

        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Employees emp = (Employees)data.Rows[e.RowIndex].DataBoundItem;

            SelectedId = emp.employeeId;
            txtID.Text = emp.employeeId;
            txtEmployeeName.Text = emp.name;
            txtRole.Text = emp.role;
            txtGender.Text = emp.gender;
            txtPhone.Text = emp.phone;
            txtSalary.Text = emp.salary.ToString();
            txtShift.Text = emp.shift;
            txtStatus.Text = emp.status;
        }
        string SelectedId = null;
        private void btUpdate_Click(object sender, EventArgs e)
        {

            try
            {
                if (SelectedId == null)
                {
                    MessageBox.Show("Select an employee from the grid first.");
                    return;
                }

                string newId = txtID.Text.Trim();

                if (string.IsNullOrEmpty(newId))
                {
                    MessageBox.Show("Employee ID cannot be empty.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
                {
                    MessageBox.Show("Please enter the employee name.");
                    return;
                }

                if (!int.TryParse(txtSalary.Text.Trim(), out int salary))
                {
                    MessageBox.Show("Salary must be a number.");
                    return;
                }
                if (newId != SelectedId)
                {
                    bool taken = db.GetEmployees().Find(x => x.employeeId == newId).Any();

                    if (taken)
                    {
                        MessageBox.Show("ID \"" + newId + "\" is already used by another employee.");
                        txtID.Focus();
                        txtID.SelectAll();
                        return;
                    }
                }
                var filter = Builders<Employees>.Filter.Eq(x => x.employeeId, SelectedId);

                var update = Builders<Employees>.Update
                    .Set(x => x.employeeId, newId)
                    .Set(x => x.name, txtEmployeeName.Text.Trim())
                    .Set(x => x.role, txtRole.Text.Trim())
                    .Set(x => x.gender, txtGender.Text.Trim())
                    .Set(x => x.phone, txtPhone.Text.Trim())
                    .Set(x => x.salary, salary)
                    .Set(x => x.shift, txtShift.Text.Trim())
                    .Set(x => x.status, txtStatus.Text.Trim());

                var result = db.GetEmployees().UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    MessageBox.Show(
                        "No employee with ID \"" + SelectedId + "\" exists.\n\n" +
                        "Select a row from the grid to update it, or click Add to create a new employee.",
                        "Employee not found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (result.ModifiedCount == 0)
                {
                    MessageBox.Show("No changes were made. The values are the same as before.",
                        "Nothing to update",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                LoadEmployees();
                ClearFields();

                MessageBox.Show("Employee updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (data.CurrentRow == null || data.CurrentRow.DataBoundItem == null)
                {
                    MessageBox.Show("Please select an employee to delete.");
                    return;
                }

                Employees emp = (Employees)data.CurrentRow.DataBoundItem;

                DialogResult confirm = MessageBox.Show("Delete employee " + emp.name + "?","Confirm delete", MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                db.GetEmployees().DeleteOne(Builders<Employees>.Filter.Eq(x => x.employeeId, emp.employeeId));

                LoadEmployees();
                ClearFields();

                MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

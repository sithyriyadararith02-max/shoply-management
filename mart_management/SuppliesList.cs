using MongoDB.Driver;
using System;
using System.Windows.Forms;
using System.Linq;

namespace mart_management
{
    public partial class SuppliesList : Form
    {
        MongoDBConnection db = new MongoDBConnection();
        public SuppliesList()
        {
            InitializeComponent();
            data.MouseWheel += data_MouseWheel;
        }

        private void lblSupplies_Click(object sender, EventArgs e)
        {

        }

        private void SuppliesList_Load(object sender, EventArgs e)
        {
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.ReadOnly = true;
            data.AutoGenerateColumns = true;

            LoadSupplies();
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
        private void LoadSupplies()
        {
            var supplies = db.GetSupplies()
                              .Find(Builders<Supplies>.Filter.Empty)
                              .ToList();

            data.DataSource = supplies;
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerList frm = new CustomerList();
            frm.Show();
            this.Hide();

        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeeList frm = new EmployeeList();
            frm.Show();
            this.Hide();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryList frm = new InventoryList();
            frm.Show();
            this.Hide();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductList frm = new ProductList();
            frm.Show();
            this.Hide();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            SaleList frm = new SaleList();
            frm.Show();
            this.Hide();
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            CustomerList frm = new CustomerList();
            frm.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

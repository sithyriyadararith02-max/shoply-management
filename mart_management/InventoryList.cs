using MongoDB.Driver;
using System;
using System.Windows.Forms;
using System.Linq;

namespace mart_management
{
    public partial class InventoryList : Form
    {
        MongoDBConnection db = new MongoDBConnection();
        public InventoryList()
        {
            InitializeComponent();
            data.MouseWheel += data_MouseWheel;
        }

        private void InventoryList_Load(object sender, EventArgs e)
        {
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.ReadOnly = true;
            data.AutoGenerateColumns = true;

            LoadInventory();
        }
        private void LoadInventory()
        {
            var inventory = db.GetInventory()
                              .Find(Builders<Inventory>.Filter.Empty)
                              .ToList();

            data.DataSource = inventory;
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

        private void btnSupplies_Click(object sender, EventArgs e)
        {
            SuppliesList frm = new SuppliesList();
            frm.Show();
            this.Hide();
        }

        private void btNext_Click(object sender, EventArgs e)
        {
            ProductList frm = new ProductList();
            frm.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

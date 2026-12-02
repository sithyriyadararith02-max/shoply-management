using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace mart_management
{
    public partial class ProductList : Form
    {
        public ProductList()
        {
            InitializeComponent();
            data.MouseWheel += data_MouseWheel;
        }
        MongoDBConnection db = new MongoDBConnection();
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.ReadOnly = true;
            
            data.AutoGenerateColumns = false;

            var client = new MongoClient("mongodb://localhost:27017");
            var db = client.GetDatabase("Mart_management");
            var collection = db.GetCollection<Product>("products");

            var list = collection.Find(_=>true).ToList();
            data.DataSource=list;

            
        }
        private string selectProductId = "";

        private void data_MouseWheel(object sender, MouseEventArgs e)
        {
            if (data.RowCount == 0) return;

            int current = data.FirstDisplayedScrollingRowIndex;
            if (current < 0) current = 0;

            int next = current - Math.Sign(e.Delta) * 3;   // 3 rows per wheel notch
            next = Math.Max(0, Math.Min(next, data.RowCount - 1));

            data.FirstDisplayedScrollingRowIndex = next;
        }

        private void LoadProducts()
        {
            var products = db.GetProducts()
            .Find(Builders<Product>.Filter.Empty)
            .ToList();

            data.DataSource = products;
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private void ShowPage(Panel page)
        {
            btnProducts.Visible = false;
            btnEmployees.Visible = false;
            page.Visible = true;
           
        }
        private void btnProducts_Click(object sender, EventArgs e)
        {
           
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeeList frm = new EmployeeList();
            frm.Show();
            this.Hide();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            CustomerList frm = new CustomerList();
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

        private void btNext_Click(object sender, EventArgs e)
        {
            SaleList frm =new SaleList();
            frm.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }


}

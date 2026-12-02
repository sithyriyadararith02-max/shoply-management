using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Driver;

namespace mart_management
{
    public partial class SaleList : Form
    {
        MongoDBConnection db = new MongoDBConnection();

        public SaleList()
        {
            InitializeComponent();
            data.MouseWheel += data_MouseWheel;
        }

        private void SaleList_Load(object sender, EventArgs e)
        {
            data.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            data.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; 
            data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            data.MultiSelect = false;
            data.ReadOnly = true;
            data.AutoGenerateColumns = true;

            LoadSales();
        }
        private void LoadSales()
        {
            try
            {
                var rows = db.GetSales()
                    .Find(Builders<Sales>.Filter.Empty)
                    .ToList()
                    .Select(s => new
                    {
                        s.saleId,
                        s.saleDate,
                        s.customerId,
                        s.employeeId,
                        Items = string.Join("\n", s.items.Select(i =>
                        i.productId + "  qty: " + i.quantity + "  price: " + i.price)),
                        s.totalAmount,
                        s.paymentMethod,
                        s.discount
                    })
                    .ToList();

                data.DataSource = rows;   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        private void btnSupplies_Click(object sender, EventArgs e)
        {
            SuppliesList frm = new SuppliesList();
            frm.Show();
            this.Hide();
        }

        private void btNext_Click(object sender, EventArgs e)
        {
            SuppliesList frm = new SuppliesList();
            frm.Show();
            this.Hide();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

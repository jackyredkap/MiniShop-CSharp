using MiniShop.Models;
using MiniShop.Services;
using System;
using System.Windows.Forms;

namespace MiniShop
{
    public partial class frmProduct : Form
    {
        private ProductService productService = new ProductService();
        private int selectedId = 0;

        public frmProduct()
        {
            InitializeComponent();

            SetupDataGridView();
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = productService.GetProducts();

            FormatDataGridView();

            lblTotal.Text = $"จำนวนสินค้า : {dgvProducts.Rows.Count} รายการ";

            decimal totalValue = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["Price"].Value != null &&
                    row.Cells["Stock"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);

                    totalValue += price * stock;
                }
            }

            lblTotalValue.Text = $"มูลค่าสินค้าทั้งหมด : {totalValue:N2} บาท";

            UpdateDashboard();
        }

        private void UpdateDashboard()
        {
            int totalProducts = dgvProducts.Rows.Count;
            decimal totalValue = 0;
            int lowStockCount = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["Price"].Value != null &&
                    row.Cells["Stock"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);

                    totalValue += price * stock;

                    if (stock <= 3)
                    {
                        lowStockCount++;
                    }
                }
            }

            lblDashTotal.Text = $"จำนวนสินค้า : {totalProducts} รายการ";
            lblDashValue.Text = $"มูลค่าสินค้า : {totalValue:N2} บาท";
            lblDashLowStock.Text = $"สินค้าใกล้หมด : {lowStockCount} รายการ";
        }
        private void FormatDataGridView()
        {
            if (dgvProducts.Columns.Count == 0)
                return;

            dgvProducts.Columns["Id"].HeaderText = "รหัส";
            dgvProducts.Columns["Name"].HeaderText = "ชื่อสินค้า";
            dgvProducts.Columns["Price"].HeaderText = "ราคา";
            dgvProducts.Columns["Stock"].HeaderText = "จำนวน";

            dgvProducts.Columns["Id"].FillWeight = 15;
            dgvProducts.Columns["Name"].FillWeight = 45;
            dgvProducts.Columns["Price"].FillWeight = 20;
            dgvProducts.Columns["Stock"].FillWeight = 20;

            dgvProducts.Columns["Id"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.Columns["Price"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvProducts.Columns["Stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";

            // จัดหัวตารางให้อยู่กึ่งกลาง
            foreach (DataGridViewColumn col in dgvProducts.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void ClearForm()
        {
            selectedId = 0;
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSellQty.Clear();

            dgvProducts.ClearSelection();

            txtName.Focus();
        }

        private bool ValidateForm(out decimal price, out int stock)
        {
            price = 0;
            stock = 0;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า");
                txtName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("กรุณากรอกราคาเป็นตัวเลข");
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("กรุณากรอกจำนวนเป็นตัวเลข");
                txtStock.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm(out decimal price, out int stock))
                return;

            Product product = new Product
            {
                Name = txtName.Text,
                Price = price,
                Stock = stock
            };

            productService.AddProduct(product);

            MessageBox.Show("เพิ่มสินค้าเรียบร้อย");
            ClearForm();
            LoadProducts();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการแก้ไข");
                return;
            }

            if (!ValidateForm(out decimal price, out int stock))
                return;

            Product product = new Product
            {
                Id = selectedId,
                Name = txtName.Text,
                Price = price,
                Stock = stock
            };

            productService.UpdateProduct(product);

            MessageBox.Show("แก้ไขสินค้าเรียบร้อย");
            ClearForm();
            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการลบ");
                return;
            }

            DialogResult result = MessageBox.Show(
                "ต้องการลบสินค้านี้หรือไม่?",
                "ยืนยันการลบ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                productService.DeleteProduct(selectedId);

                MessageBox.Show("ลบสินค้าเรียบร้อย");
                ClearForm();
                LoadProducts();
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Name"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = productService.SearchProducts(txtSearch.Text);

            FormatDataGridView();

            lblTotal.Text = $"จำนวนสินค้า : {dgvProducts.Rows.Count} รายการ";

            UpdateDashboard();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ClearForm();
            LoadProducts();
        }

        private void SetupDataGridView()
        {
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.MultiSelect = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการขาย");
                return;
            }

            if (!int.TryParse(txtSellQty.Text, out int sellQty))
            {
                MessageBox.Show("กรุณากรอกจำนวนขายเป็นตัวเลข");
                txtSellQty.Focus();
                return;
            }

            if (sellQty <= 0)
            {
                MessageBox.Show("จำนวนขายต้องมากกว่า 0");
                txtSellQty.Focus();
                return;
            }

            int currentStock = int.Parse(txtStock.Text);

            if (sellQty > currentStock)
            {
                MessageBox.Show("จำนวนสินค้าไม่เพียงพอ");
                txtSellQty.Focus();
                return;
            }

            int newStock = currentStock - sellQty;

            Product product = new Product
            {
                Id = selectedId,
                Name = txtName.Text,
                Price = decimal.Parse(txtPrice.Text),
                Stock = newStock
            };

            productService.UpdateProduct(product);

            MessageBox.Show("ขายสินค้าเรียบร้อย");

            ClearForm();
            LoadProducts();
        }
    }
}
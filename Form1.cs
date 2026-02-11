using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite; // อย่าลืม Install NuGet: System.Data.SQLite
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace jATUPORN
{
    public partial class Form1 : Form
    {
        // --- ตั้งค่า Database ---
        string dbFile = "MyShop.db";
        string connString;

        // --- ตัวแปรสำหรับตะกร้าสินค้า ---
        List<CartItem> shoppingCart = new List<CartItem>();
        int selectedProductId = 0;

        public Form1()
        {
            InitializeComponent(); // เรียกใช้หน้าจอจาก Designer

            connString = $"Data Source={dbFile};Version=3;";
            InitDatabase();
            SetupEvents();
            LoadData();
        }

        class CartItem
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public double Price { get; set; }
            public int Qty { get; set; }
            public double Total => Price * Qty;
        }

        // --- Database ---
        private void InitDatabase()
        {
            if (!File.Exists(dbFile)) SQLiteConnection.CreateFile(dbFile);
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                string sql = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT, Price REAL, Stock INTEGER
                    );
                    CREATE TABLE IF NOT EXISTS Sales (
                        SaleID INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleDate DATETIME, Total REAL
                    );";
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn)) cmd.ExecuteNonQuery();
            }
        }

        private void ExecuteSql(string sql)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn)) cmd.ExecuteNonQuery();
            }
        }

        private DataTable GetDataTable(string sql)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                using (SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void LoadData()
        {
            string sql = "SELECT * FROM Products";
            DataTable dt = GetDataTable(sql);
            if (dgvStock != null) dgvStock.DataSource = dt;
            if (dgvPOS != null) dgvPOS.DataSource = dt;
        }

        // --- เชื่อมปุ่ม (Event Binding) ---
        private void SetupEvents()
        {
            // หน้า Stock
            this.btnSave.Click += (s, e) => BtnSave_Click();
            this.btnDel.Click += (s, e) => BtnDel_Click();
            this.dgvStock.CellClick += DgvStock_CellClick;

            // หน้า POS
            this.btnAddCart.Click += (s, e) => BtnAddCart_Click();
            this.btnPay.Click += (s, e) => BtnPay_Click();
            this.btnClear.Click += (s, e) => { shoppingCart.Clear(); RefreshCart(); };

            // หน้า Report
            this.btnReport.Click += (s, e) => { dgvReport.DataSource = GetDataTable("SELECT * FROM Sales"); };
        }

        // --- Logic: Stock ---
        private void BtnSave_Click()
        {
            if (string.IsNullOrEmpty(txtName.Text)) return;
            if (selectedProductId == 0)
            {
                ExecuteSql($"INSERT INTO Products (Name, Price, Stock) VALUES ('{txtName.Text}', {txtPrice.Text}, {txtStock.Text})");
            }
            else
            {
                ExecuteSql($"UPDATE Products SET Name='{txtName.Text}', Price={txtPrice.Text}, Stock={txtStock.Text} WHERE ID={selectedProductId}");
            }
            MessageBox.Show("บันทึกสำเร็จ");
            ClearInputs();
            LoadData();
        }

        private void BtnDel_Click()
        {
            if (selectedProductId == 0) return;
            if (MessageBox.Show("ยืนยันลบ?", "แจ้งเตือน", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ExecuteSql($"DELETE FROM Products WHERE ID={selectedProductId}");
                LoadData();
                ClearInputs();
            }
        }

        private void DgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvStock.Rows[e.RowIndex];
                selectedProductId = Convert.ToInt32(row.Cells["ID"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
            }
        }

        private void ClearInputs()
        {
            txtName.Clear(); txtPrice.Clear(); txtStock.Clear();
            selectedProductId = 0;
        }

        // --- Logic: POS ---
        private void BtnAddCart_Click()
        {
            if (dgvPOS.SelectedRows.Count == 0) return;
            var row = dgvPOS.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string name = row.Cells["Name"].Value.ToString();
            double price = Convert.ToDouble(row.Cells["Price"].Value);
            int stock = Convert.ToInt32(row.Cells["Stock"].Value);

            var item = shoppingCart.FirstOrDefault(x => x.ID == id);
            int currentQty = (item != null) ? item.Qty : 0;

            if (currentQty + 1 > stock) { MessageBox.Show("ของหมด/ไม่พอ"); return; }

            if (item != null) item.Qty++;
            else shoppingCart.Add(new CartItem { ID = id, Name = name, Price = price, Qty = 1 });

            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = shoppingCart;
            lblTotal.Text = shoppingCart.Sum(x => x.Total).ToString("N2");
        }

        private void BtnPay_Click()
        {
            if (shoppingCart.Count == 0) return;
            double total = double.Parse(lblTotal.Text);

            foreach (var item in shoppingCart)
                ExecuteSql($"UPDATE Products SET Stock = Stock - {item.Qty} WHERE ID={item.ID}");

            ExecuteSql($"INSERT INTO Sales (SaleDate, Total) VALUES ('{DateTime.Now}', {total})");
            MessageBox.Show("ขายเรียบร้อย!");
            shoppingCart.Clear();
            RefreshCart();
            LoadData();
        }
    }
}
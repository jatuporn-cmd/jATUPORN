namespace jATUPORN
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPOS = new System.Windows.Forms.TabPage();
            this.dgvPOS = new System.Windows.Forms.DataGridView();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.btnAddCart = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTitleTotal = new System.Windows.Forms.Label();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDel = new System.Windows.Forms.Button();
            this.lblL1 = new System.Windows.Forms.Label();
            this.lblL2 = new System.Windows.Forms.Label();
            this.lblL3 = new System.Windows.Forms.Label();
            this.tabReport = new System.Windows.Forms.TabPage();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.btnReport = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabPOS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPOS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            this.tabReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPOS);
            this.tabControl1.Controls.Add(this.tabStock);
            this.tabControl1.Controls.Add(this.tabReport);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(900, 600);
            this.tabControl1.TabIndex = 0;

            // 
            // tabPOS (หน้าขาย)
            // 
            this.tabPOS.Controls.Add(this.dgvPOS);
            this.tabPOS.Controls.Add(this.dgvCart);
            this.tabPOS.Controls.Add(this.btnAddCart);
            this.tabPOS.Controls.Add(this.btnPay);
            this.tabPOS.Controls.Add(this.btnClear);
            this.tabPOS.Controls.Add(this.lblTotal);
            this.tabPOS.Controls.Add(this.lblTitleTotal);
            this.tabPOS.Location = new System.Drawing.Point(4, 25);
            this.tabPOS.Name = "tabPOS";
            this.tabPOS.Padding = new System.Windows.Forms.Padding(3);
            this.tabPOS.Text = "ขายหน้าร้าน";
            this.tabPOS.UseVisualStyleBackColor = true;

            // Controls in POS
            this.dgvPOS.Location = new System.Drawing.Point(20, 20);
            this.dgvPOS.Size = new System.Drawing.Size(400, 500);
            this.dgvPOS.Name = "dgvPOS";
            this.dgvPOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvCart.Location = new System.Drawing.Point(450, 20);
            this.dgvCart.Size = new System.Drawing.Size(400, 350);
            this.dgvCart.Name = "dgvCart";

            this.btnAddCart.Text = "เพิ่มลงตะกร้า ->";
            this.btnAddCart.Location = new System.Drawing.Point(450, 390);
            this.btnAddCart.Size = new System.Drawing.Size(120, 40);
            this.btnAddCart.Name = "btnAddCart";

            this.lblTitleTotal.Text = "ยอดรวม:";
            this.lblTitleTotal.Location = new System.Drawing.Point(600, 400);
            this.lblTitleTotal.AutoSize = true;

            this.lblTotal.Text = "0.00";
            this.lblTotal.Location = new System.Drawing.Point(700, 390);
            this.lblTotal.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Green;
            this.lblTotal.Name = "lblTotal";

            this.btnPay.Text = "ชำระเงิน";
            this.btnPay.Location = new System.Drawing.Point(450, 450);
            this.btnPay.Size = new System.Drawing.Size(400, 50);
            this.btnPay.BackColor = System.Drawing.Color.LightGreen;
            this.btnPay.Name = "btnPay";

            this.btnClear.Text = "ล้าง";
            this.btnClear.Location = new System.Drawing.Point(800, 390);
            this.btnClear.Size = new System.Drawing.Size(50, 40);
            this.btnClear.Name = "btnClear";

            // 
            // tabStock (หน้าสต็อก)
            // 
            this.tabStock.Controls.Add(this.dgvStock);
            this.tabStock.Controls.Add(this.txtName);
            this.tabStock.Controls.Add(this.txtPrice);
            this.tabStock.Controls.Add(this.txtStock);
            this.tabStock.Controls.Add(this.btnSave);
            this.tabStock.Controls.Add(this.btnDel);
            this.tabStock.Controls.Add(this.lblL1);
            this.tabStock.Controls.Add(this.lblL2);
            this.tabStock.Controls.Add(this.lblL3);
            this.tabStock.Name = "tabStock";
            this.tabStock.Text = "จัดการสต็อก";
            this.tabStock.UseVisualStyleBackColor = true;

            // Controls in Stock
            this.lblL1.Text = "ชื่อสินค้า:"; this.lblL1.Location = new System.Drawing.Point(20, 30);
            this.txtName.Location = new System.Drawing.Point(100, 27); this.txtName.Name = "txtName"; this.txtName.Size = new System.Drawing.Size(200, 22);

            this.lblL2.Text = "ราคา:"; this.lblL2.Location = new System.Drawing.Point(20, 70);
            this.txtPrice.Location = new System.Drawing.Point(100, 67); this.txtPrice.Name = "txtPrice";

            this.lblL3.Text = "จำนวน:"; this.lblL3.Location = new System.Drawing.Point(20, 110);
            this.txtStock.Location = new System.Drawing.Point(100, 107); this.txtStock.Name = "txtStock";

            this.btnSave.Text = "บันทึก";
            this.btnSave.Location = new System.Drawing.Point(100, 150);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.Name = "btnSave";

            this.btnDel.Text = "ลบ";
            this.btnDel.Location = new System.Drawing.Point(210, 150);
            this.btnDel.Size = new System.Drawing.Size(90, 40);
            this.btnDel.Name = "btnDel";
            this.btnDel.BackColor = System.Drawing.Color.Salmon;

            this.dgvStock.Location = new System.Drawing.Point(350, 20);
            this.dgvStock.Size = new System.Drawing.Size(500, 500);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // 
            // tabReport (หน้ารายงาน)
            // 
            this.tabReport.Controls.Add(this.dgvReport);
            this.tabReport.Controls.Add(this.btnReport);
            this.tabReport.Name = "tabReport";
            this.tabReport.Text = "รายงาน";
            this.tabReport.UseVisualStyleBackColor = true;

            this.btnReport.Text = "โหลดรายงานยอดขาย";
            this.btnReport.Location = new System.Drawing.Point(20, 20);
            this.btnReport.Size = new System.Drawing.Size(200, 40);
            this.btnReport.Name = "btnReport";

            this.dgvReport.Location = new System.Drawing.Point(20, 80);
            this.dgvReport.Size = new System.Drawing.Size(800, 450);
            this.dgvReport.Name = "dgvReport";

            // 
            // Form1 Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Thuna Shop System";

            this.tabControl1.ResumeLayout(false);
            this.tabPOS.ResumeLayout(false);
            this.tabPOS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPOS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.tabStock.ResumeLayout(false);
            this.tabStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            this.tabReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // ประกาศตัวแปรหน้าจอ
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPOS, tabStock, tabReport;

        // POS Controls
        private System.Windows.Forms.DataGridView dgvPOS, dgvCart;
        private System.Windows.Forms.Button btnAddCart, btnPay, btnClear;
        private System.Windows.Forms.Label lblTotal, lblTitleTotal;

        // Stock Controls
        private System.Windows.Forms.DataGridView dgvStock;
        private System.Windows.Forms.TextBox txtName, txtPrice, txtStock;
        private System.Windows.Forms.Button btnSave, btnDel;
        private System.Windows.Forms.Label lblL1, lblL2, lblL3;

        // Report Controls
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Button btnReport;
    }
}
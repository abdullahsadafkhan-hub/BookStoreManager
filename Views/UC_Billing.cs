using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BookStoreManager.Data;

namespace BookStoreManager.Views
{
    public partial class UC_Billing : UserControl
    {
        private DataGridView gridInventory;
        private TextBox txtQty, txtBookTitle, txtPrice, txtTotal, txtSearch;
        private int selectedBookId = -1;

        public UC_Billing()
        {
            InitializeUI();
            LoadInventory();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(236, 240, 241);

            // --- Header ---
            Label lblHeader = new Label
            {
                Text = "Point of Sale | Billing System",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White
            };
            this.Controls.Add(lblHeader);

            // --- Left Panel (Search & Checkout Combined) ---
            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 320,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // 1. Search Section (Moved to the front/top)
            Label lblSearch = new Label { Text = "Search Book by Title:", Top = 20, Left = 20, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(45, 52, 71) };
            txtSearch = new TextBox { Top = 45, Left = 20, Width = 260, Font = new Font("Segoe UI", 12), BackColor = Color.WhiteSmoke };
            txtSearch.TextChanged += (s, e) => FilterBooks(txtSearch.Text);

            // A subtle separator line
            Label line = new Label { Top = 90, Left = 20, Width = 260, Height = 2, BackColor = Color.FromArgb(236, 240, 241) };

            pnlLeft.Controls.Add(lblSearch);
            pnlLeft.Controls.Add(txtSearch);
            pnlLeft.Controls.Add(line);

            // 2. Checkout Details (Shifted down below search)
            Label lblC = new Label { Text = "Checkout Details", Font = new Font("Segoe UI", 14, FontStyle.Bold), Top = 110, Left = 20, Width = 250, ForeColor = Color.FromArgb(45, 52, 71) };
            pnlLeft.Controls.Add(lblC);

            txtBookTitle = AddReadOnlyInput(pnlLeft, "Selected Book:", 150);
            txtPrice = AddReadOnlyInput(pnlLeft, "Unit Price ($):", 220);

            Label lblQ = new Label { Text = "Quantity to Sell:", Top = 290, Left = 20, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray };
            txtQty = new TextBox { Top = 315, Left = 20, Width = 260, Font = new Font("Segoe UI", 14), BackColor = Color.FromArgb(255, 250, 205) };
            txtQty.TextChanged += (s, e) => CalculateTotal();
            pnlLeft.Controls.Add(lblQ); pnlLeft.Controls.Add(txtQty);

            txtTotal = AddReadOnlyInput(pnlLeft, "Grand Total ($):", 370);
            txtTotal.ForeColor = Color.DarkRed;
            txtTotal.Font = new Font("Segoe UI", 16, FontStyle.Bold);

            Button btnSell = new Button
            {
                Text = "CONFIRM SALE",
                Top = 450,
                Left = 20,
                Width = 260,
                Height = 55,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSell.FlatAppearance.BorderSize = 0;
            btnSell.Click += (s, e) => ProcessSale();
            pnlLeft.Controls.Add(btnSell);

            this.Controls.Add(pnlLeft);

            // --- Right Panel (Inventory Selection Grid) ---
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            gridInventory = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                EnableHeadersVisualStyles = false
            };

            gridInventory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 52, 71);
            gridInventory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridInventory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridInventory.ColumnHeadersHeight = 40;
            gridInventory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridInventory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            gridInventory.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            gridInventory.RowTemplate.Height = 35;

            gridInventory.CellClick += (s, e) => SelectBook();

            pnlRight.Controls.Add(gridInventory);

            this.Controls.Add(pnlRight);

            // Fixes the WinForms overlapping bug
            pnlRight.BringToFront();
        }

        private TextBox AddReadOnlyInput(Panel p, string l, int t)
        {
            p.Controls.Add(new Label { Text = l, Top = t, Left = 20, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray });
            TextBox tb = new TextBox { Top = t + 25, Left = 20, Width = 260, ReadOnly = true, BackColor = Color.WhiteSmoke, Font = new Font("Segoe UI", 12) };
            p.Controls.Add(tb);
            return tb;
        }

        private void LoadInventory()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Title, Price, StockQuantity FROM Books WHERE StockQuantity > 0", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridInventory.DataSource = dt;
            }
        }

        private void FilterBooks(string titleFilter)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT Id, Title, Price, StockQuantity FROM Books WHERE StockQuantity > 0 AND Title LIKE @t";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@t", "%" + titleFilter + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridInventory.DataSource = dt;
            }
        }

        private void SelectBook()
        {
            if (gridInventory.SelectedRows.Count > 0)
            {
                var row = gridInventory.SelectedRows[0];
                selectedBookId = Convert.ToInt32(row.Cells["Id"].Value);
                txtBookTitle.Text = row.Cells["Title"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();

                txtQty.Text = "1";
                txtQty.Focus();
                txtQty.SelectAll();

                CalculateTotal();
            }
        }

        private void CalculateTotal()
        {
            if (decimal.TryParse(txtPrice.Text, out decimal p) && int.TryParse(txtQty.Text, out int q))
            {
                txtTotal.Text = (p * q).ToString("F2");
            }
            else
            {
                txtTotal.Text = "0.00";
            }
        }

        private void ProcessSale()
        {
            if (selectedBookId == -1 || string.IsNullOrEmpty(txtQty.Text))
            {
                MessageBox.Show("Please select a book and enter a valid quantity.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qtyToSell) || qtyToSell <= 0)
            {
                MessageBox.Show("Quantity must be a valid number greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int currentStock = Convert.ToInt32(gridInventory.SelectedRows[0].Cells["StockQuantity"].Value);

            if (qtyToSell > currentStock)
            {
                MessageBox.Show($"Not enough stock! Only {currentStock} items left.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var trans = conn.BeginTransaction();
                try
                {
                    string updateSql = "UPDATE Books SET StockQuantity = StockQuantity - @q WHERE Id = @id";
                    SqlCommand cmd1 = new SqlCommand(updateSql, conn, trans);
                    cmd1.Parameters.AddWithValue("@q", qtyToSell);
                    cmd1.Parameters.AddWithValue("@id", selectedBookId);
                    cmd1.ExecuteNonQuery();

                    string saleSql = "INSERT INTO Sales (BookId, Qty, TotalPrice) VALUES (@bid, @q, @tp)";
                    SqlCommand cmd2 = new SqlCommand(saleSql, conn, trans);
                    cmd2.Parameters.AddWithValue("@bid", selectedBookId);
                    cmd2.Parameters.AddWithValue("@q", qtyToSell);
                    cmd2.Parameters.AddWithValue("@tp", decimal.Parse(txtTotal.Text));
                    cmd2.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Sale Processed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadInventory();
                    txtSearch.Clear();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            txtBookTitle.Clear(); txtPrice.Clear(); txtQty.Clear(); txtTotal.Clear();
            selectedBookId = -1;
        }
    }
}
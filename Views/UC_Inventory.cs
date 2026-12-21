using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BookStoreManager.Data;

namespace BookStoreManager.Views
{
    public partial class UC_Inventory : UserControl
    {
        private DataGridView grid;
        private TextBox tTitle, tAuthor, tPrice, tStock, txtSearch;

        public UC_Inventory()
        {
            InitializeUI();
            RefreshData();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;

            // --- Left Panel (Control Panel) ---
            Panel pnlEntry = new Panel { Dock = DockStyle.Left, Width = 250, BackColor = Color.FromArgb(245, 245, 245) };

            Label lblEntry = new Label { Text = "Inventory Control", Top = 20, Left = 20, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(45, 52, 71) };
            pnlEntry.Controls.Add(lblEntry);

            tTitle = AddInput(pnlEntry, "Book Title", 60);
            tAuthor = AddInput(pnlEntry, "Author", 120);
            tPrice = AddInput(pnlEntry, "Price ($)", 180);
            tStock = AddInput(pnlEntry, "Stock Quantity", 240);

            // Add Button
            Button btnAdd = new Button
            {
                Text = "Add to Database",
                Top = 310,
                Left = 25,
                Width = 200,
                Height = 40,
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAdd.Click += (s, e) => AddBook();

            // Delete Button (New)
            Button btnDelete = new Button
            {
                Text = "Delete Selected",
                Top = 360,
                Left = 25,
                Width = 200,
                Height = 40,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnDelete.Click += (s, e) => DeleteBook();

            pnlEntry.Controls.Add(btnAdd);
            pnlEntry.Controls.Add(btnDelete);

            // --- Right Panel (Grid & Search) ---
            Panel pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            txtSearch = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 12) };
            txtSearch.TextChanged += (s, e) => SearchBooks(txtSearch.Text);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            pnlGrid.Controls.Add(grid);
            pnlGrid.Controls.Add(new Label { Text = "Search Inventory (Title/Author):", Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.BottomLeft });
            pnlGrid.Controls.Add(txtSearch);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlEntry);
        }

        private TextBox AddInput(Panel p, string l, int t)
        {
            p.Controls.Add(new Label { Text = l, Top = t, Left = 25, AutoSize = true, ForeColor = Color.DimGray });
            TextBox tb = new TextBox { Top = t + 20, Left = 25, Width = 200, Font = new Font("Segoe UI", 10) };
            p.Controls.Add(tb);
            return tb;
        }

        private void RefreshData()
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Books", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Load Error: " + ex.Message); }
        }

        private void AddBook()
        {
            if (string.IsNullOrWhiteSpace(tTitle.Text)) return;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string sql = "INSERT INTO Books (Title, Author, Price, StockQuantity) VALUES (@t, @a, @p, @s)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@t", tTitle.Text);
                    cmd.Parameters.AddWithValue("@a", tAuthor.Text);
                    cmd.Parameters.AddWithValue("@p", decimal.Parse(tPrice.Text));
                    cmd.Parameters.AddWithValue("@s", int.Parse(tStock.Text));

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                RefreshData();
                ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show("Add Error: " + ex.Message); }
        }

        private void DeleteBook()
        {
            if (grid.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
                string title = grid.SelectedRows[0].Cells["Title"].Value.ToString();

                var result = MessageBox.Show($"Delete '{title}' from database?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = DatabaseHelper.GetConnection())
                        {
                            string sql = "DELETE FROM Books WHERE Id = @id";
                            SqlCommand cmd = new SqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        RefreshData();
                    }
                    catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
                }
            }
            else
            {
                MessageBox.Show("Please select a book from the list first!");
            }
        }

        private void SearchBooks(string filter)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM Books WHERE Title LIKE @f OR Author LIKE @f";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@f", "%" + filter + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                grid.DataSource = dt;
            }
        }

        private void ClearInputs()
        {
            tTitle.Clear(); tAuthor.Clear(); tPrice.Clear(); tStock.Clear();
        }
    }
}



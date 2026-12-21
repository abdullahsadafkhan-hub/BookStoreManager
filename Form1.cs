using System;
using System.Drawing;
using System.Windows.Forms;
using BookStoreManager.Views;

namespace BookStoreManager
{
    public partial class Form1 : Form
    {
        private Panel mainContainer;

        public Form1()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "BookStore Manager Pro | Dashboard";
            this.Size = new Size(1100, 650);

            // Sidebar
            Panel sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(45, 52, 71) };

            Button btnInv = CreateNavButton("Inventory", 100, sidebar);
            btnInv.Click += (s, e) => ShowPage(new UC_Inventory());

            Button btnBill = CreateNavButton("Billing", 160, sidebar);
            btnBill.Click += (s, e) => ShowPage(new UC_Billing());

            // Container
            mainContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            this.Controls.Add(mainContainer);
            this.Controls.Add(sidebar);
        }

        private Button CreateNavButton(string text, int top, Panel p)
        {
            Button b = new Button { Text = text, Top = top, Left = 10, Width = 200, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            p.Controls.Add(b); return b;
        }

        private void ShowPage(UserControl page)
        {
            mainContainer.Controls.Clear();
            page.Dock = DockStyle.Fill;
            mainContainer.Controls.Add(page);
        }
    }
}
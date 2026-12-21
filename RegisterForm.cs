using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookStoreManager
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnRegister;

        public RegisterForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Membership Registration";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 52, 71);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblTitle = new Label { Text = "Join BookStore Pro", ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), Top = 30, Left = 50, Width = 300, Height = 40 };
            Label lblUser = new Label { Text = "Full Name:", Top = 90, Left = 50, ForeColor = Color.Silver, AutoSize = true };
            txtUsername = new TextBox { Top = 115, Left = 50, Width = 280, Font = new Font("Segoe UI", 11) };
            Label lblPass = new Label { Text = "Set Password:", Top = 160, Left = 50, ForeColor = Color.Silver, AutoSize = true };
            txtPassword = new TextBox { Top = 185, Left = 50, Width = 280, Font = new Font("Segoe UI", 11), UseSystemPasswordChar = true };

            btnRegister = new Button
            {
                Text = "Create Membership",
                Top = 240,
                Left = 50,
                Width = 280,
                Height = 45,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRegister.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) return;
                this.Hide();
                new Form1().ShowDialog();
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnRegister });
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class LoginForm : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";

        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color textMuted = ColorTranslator.FromHtml("#B8A0AE");
        private readonly Color inputBg = ColorTranslator.FromHtml("#1A1625");

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = bgMain;
            this.ForeColor = textMain;

            lblTitle.ForeColor = textMain;
            lblSubtitle.ForeColor = textMuted;

            StyleTextBox(txtUsername);
            StyleTextBox(txtPassword);

            btnLogin.BackColor = accent;
            btnLogin.ForeColor = bgMain;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Segoe UI Semibold", 11F);

            btnGoToRegister.ForeColor = accent;
            btnGoToRegister.FlatStyle = FlatStyle.Flat;
            btnGoToRegister.FlatAppearance.BorderSize = 0;
            btnGoToRegister.Cursor = Cursors.Hand;

            btnForgotPassword.ForeColor = textMuted;
            btnForgotPassword.FlatStyle = FlatStyle.Flat;
            btnForgotPassword.FlatAppearance.BorderSize = 0;
            btnForgotPassword.Cursor = Cursors.Hand;
        }

        private void StyleTextBox(TextBox tb)
        {
            tb.BackColor = inputBg;
            tb.ForeColor = textMain;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 11F);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT id, role FROM Users WHERE username = @username AND password_hash = @password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32(0);
                                string role = reader.GetString(1);

                                Form1 mainForm = new Form1();
                                mainForm.CurrentUserRole = role;
                                mainForm.CurrentUsername = username;
                                mainForm.CurrentUserId = userId;

                                this.Hide();
                                mainForm.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            ForgotPasswordForm forgotForm = new ForgotPasswordForm();
            forgotForm.ShowDialog();
        }
    }
}
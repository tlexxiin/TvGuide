using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class ChangePasswordForm : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";
        private string _username;

        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color textMuted = ColorTranslator.FromHtml("#B8A0AE");
        private readonly Color inputBg = ColorTranslator.FromHtml("#1A1625");

        public ChangePasswordForm(string username)
        {
            InitializeComponent();
            _username = username;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = bgMain;
            this.ForeColor = textMain;

            lblTitle.ForeColor = textMain;
            lblSubtitle.ForeColor = textMuted;

            StyleTextBox(txtOldPassword);
            StyleTextBox(txtNewPassword);
            StyleTextBox(txtConfirmPassword);

            btnSave.BackColor = accent;
            btnSave.ForeColor = bgMain;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Font = new Font("Segoe UI Semibold", 11F);

            btnSave.MouseEnter += (s, e) => btnSave.BackColor = ColorTranslator.FromHtml("#D4AFC0");
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = accent;
        }

        private void StyleTextBox(TextBox tb)
        {
            tb.BackColor = inputBg;
            tb.ForeColor = textMain;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 11F);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Новый пароль и подтверждение не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"UPDATE Users SET password_hash = @newPass WHERE username = @username AND password_hash = @oldPass";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@newPass", newPass);
                        command.Parameters.AddWithValue("@username", _username);
                        command.Parameters.AddWithValue("@oldPass", oldPass);

                        int rows = command.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Пароль успешно изменён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный старый пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";

        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color textMuted = ColorTranslator.FromHtml("#B8A0AE");
        private readonly Color inputBg = ColorTranslator.FromHtml("#1A1625");

        public ForgotPasswordForm()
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
            StyleTextBox(txtEmail);
            StyleTextBox(txtNewPassword);

            btnReset.BackColor = accent;
            btnReset.ForeColor = bgMain;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Cursor = Cursors.Hand;
            btnReset.Font = new Font("Segoe UI Semibold", 11F);

            btnReset.MouseEnter += (s, e) => btnReset.BackColor = ColorTranslator.FromHtml("#D4AFC0");
            btnReset.MouseLeave += (s, e) => btnReset.BackColor = accent;
        }

        private void StyleTextBox(TextBox tb)
        {
            tb.BackColor = inputBg;
            tb.ForeColor = textMain;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 11F);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Users SET password_hash = @newPass WHERE username = @user AND email = @email";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@newPass", newPass);
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.Parameters.AddWithValue("@email", email);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Пароль успешно сброшен! Теперь можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Пользователь с таким логином и email не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
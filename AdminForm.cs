using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class AdminForm : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";

        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color bgPanel = ColorTranslator.FromHtml("#1A1625");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color textMuted = ColorTranslator.FromHtml("#B8A0AE");
        private readonly Color inputBg = ColorTranslator.FromHtml("#1A1625");

        public AdminForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadAllCombos();
        }

        private void ApplyTheme()
        {
            this.BackColor = bgMain;
            this.ForeColor = textMain;

            // Красим вкладки
            tabControl.BackColor = bgMain;
            tabPrograms.BackColor = bgMain;
            tabChannels.BackColor = bgMain;
            tabGenres.BackColor = bgMain;
            tabBroadcasts.BackColor = bgMain;

            // Заголовки
            lblProgTitle.ForeColor = textMain;
            lblChanTitle.ForeColor = textMain;
            lblGenreTitle.ForeColor = textMain;
            lblBroadTitle.ForeColor = textMain;

            // Текстовые поля и комбобоксы
            StyleTextBox(txtTitle); StyleTextBox(txtDesc);
            StyleTextBox(txtChannelName); StyleTextBox(txtChannelDesc);
            StyleTextBox(txtGenreName);

            numAge.BackColor = inputBg; numAge.ForeColor = textMain; numAge.BorderStyle = BorderStyle.FixedSingle;
            cmbGenre.BackColor = inputBg; cmbGenre.ForeColor = textMain;
            cmbChannel.BackColor = inputBg; cmbChannel.ForeColor = textMain;
            cmbProgram.BackColor = inputBg; cmbProgram.ForeColor = textMain;

            // Дата и время
            dtpStart.CalendarMonthBackground = bgPanel;
            dtpStart.CalendarForeColor = textMain;
            dtpEnd.CalendarMonthBackground = bgPanel;
            dtpEnd.CalendarForeColor = textMain;

            // Кнопки
            Button[] buttons = { btnAddProgram, btnAddChannel, btnAddGenre, btnAddBroadcast };
            foreach (var btn in buttons)
            {
                btn.BackColor = accent;
                btn.ForeColor = bgMain;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI Semibold", 11F);
                btn.MouseEnter += (s, e) => btn.BackColor = ColorTranslator.FromHtml("#D4AFC0");
                btn.MouseLeave += (s, e) => btn.BackColor = accent;
            }
        }

        private void StyleTextBox(TextBox tb)
        {
            tb.BackColor = inputBg;
            tb.ForeColor = textMain;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.Font = new Font("Segoe UI", 11F);
        }

        private void LoadAllCombos()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Жанры
                    SqlDataAdapter daGenres = new SqlDataAdapter("SELECT id, name FROM Genres ORDER BY name", conn);
                    DataTable dtGenres = new DataTable();
                    daGenres.Fill(dtGenres);
                    cmbGenre.DataSource = dtGenres;
                    cmbGenre.DisplayMember = "name";
                    cmbGenre.ValueMember = "id";

                    // Каналы
                    SqlDataAdapter daChannels = new SqlDataAdapter("SELECT id, name FROM Channels ORDER BY name", conn);
                    DataTable dtChannels = new DataTable();
                    daChannels.Fill(dtChannels);
                    cmbChannel.DataSource = dtChannels;
                    cmbChannel.DisplayMember = "name";
                    cmbChannel.ValueMember = "id";

                    // Передачи
                    SqlDataAdapter daPrograms = new SqlDataAdapter("SELECT id, title FROM TvPrograms ORDER BY title", conn);
                    DataTable dtPrograms = new DataTable();
                    daPrograms.Fill(dtPrograms);
                    cmbProgram.DataSource = dtPrograms;
                    cmbProgram.DisplayMember = "title";
                    cmbProgram.ValueMember = "id";
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки данных: " + ex.Message); }
            }
        }

        // --- ДОБАВЛЕНИЕ ПЕРЕДАЧИ ---
        private void btnAddProgram_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Введите название!"); return; }
            if (cmbGenre.SelectedValue == null) { MessageBox.Show("Выберите жанр!"); return; }

            string query = "INSERT INTO TvPrograms (title, description, age_rating, genre_id) VALUES (@title, @description, @age, @genre)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@description", txtDesc.Text.Trim());
                        cmd.Parameters.AddWithValue("@age", (int)numAge.Value);
                        cmd.Parameters.AddWithValue("@genre", (int)cmbGenre.SelectedValue);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Передача добавлена!");
                        txtTitle.Clear(); txtDesc.Clear();
                        LoadAllCombos();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        // --- ДОБАВЛЕНИЕ КАНАЛА ---
        private void btnAddChannel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChannelName.Text)) { MessageBox.Show("Введите название канала!"); return; }

            string query = "INSERT INTO Channels (name, description) VALUES (@name, @desc)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtChannelName.Text.Trim());
                        cmd.Parameters.AddWithValue("@desc", txtChannelDesc.Text.Trim());
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Канал добавлен!");
                        txtChannelName.Clear(); txtChannelDesc.Clear();
                        LoadAllCombos();
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        // --- ДОБАВЛЕНИЕ ЖАНРА ---
        private void btnAddGenre_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGenreName.Text)) { MessageBox.Show("Введите название жанра!"); return; }

            string query = "INSERT INTO Genres (name) VALUES (@name)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtGenreName.Text.Trim());
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Жанр добавлен!");
                        txtGenreName.Clear();
                        LoadAllCombos(); // Обновляем список жанров во вкладке "Передачи"
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        // --- ДОБАВЛЕНИЕ В РАСПИСАНИЕ ---
        private void btnAddBroadcast_Click(object sender, EventArgs e)
        {
            if (cmbChannel.SelectedValue == null || cmbProgram.SelectedValue == null) { MessageBox.Show("Выберите канал и передачу!"); return; }
            if (dtpStart.Value >= dtpEnd.Value) { MessageBox.Show("Время окончания должно быть позже времени начала!"); return; }

            string query = "INSERT INTO Broadcasts (channel_id, program_id, start_time, end_time) VALUES (@chan, @prog, @start, @end)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@chan", (int)cmbChannel.SelectedValue);
                        cmd.Parameters.AddWithValue("@prog", (int)cmbProgram.SelectedValue);
                        cmd.Parameters.AddWithValue("@start", dtpStart.Value);
                        cmd.Parameters.AddWithValue("@end", dtpEnd.Value);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Передача успешно поставлена в эфир!");
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }
    }
}
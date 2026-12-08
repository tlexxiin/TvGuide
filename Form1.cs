using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";
        public string CurrentUserRole { get; set; } = "user";
        public string CurrentUsername { get; set; } = "";
        public int CurrentUserId { get; set; }

        private int _selectedChannelId = 0;
        private Button _activeChannelButton = null;

        // Цвета темы
        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color bgPanel = ColorTranslator.FromHtml("#1A1625");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color textMuted = ColorTranslator.FromHtml("#B8A0AE");
        private readonly Color buttonBg = ColorTranslator.FromHtml("#2A2435");
        private readonly Color border = ColorTranslator.FromHtml("#3D3345");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            dtpDate.Value = new DateTime(2026, 12, 16);
            UpdateDayOfWeek();
            btnAdmin.Visible = (CurrentUserRole == "admin");

            // Показываем имя пользователя
            lblUser.Text = $"👤  {CurrentUsername}";

            LoadChannels();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDayOfWeek();
            if (_selectedChannelId != 0)
                LoadScheduleForChannel();
        }

        private void UpdateDayOfWeek()
        {
            string[] days = { "Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            lblDayOfWeek.Text = days[(int)dtpDate.Value.DayOfWeek];
        }

        private void ApplyTheme()
        {
            this.BackColor = bgMain;
            this.ForeColor = textMain;

            // Верхняя панель
            pnlTop.BackColor = bgPanel;
            pnlTop.Padding = new Padding(15, 10, 15, 10);

            lblDayOfWeek.ForeColor = accent;
            lblDayOfWeek.Font = new Font("Segoe UI Semibold", 14F);
            lblUser.ForeColor = textMuted;

            // Кнопки верхней панели
            StyleButton(btnLoadSchedule, true);   // акцентная
            StyleButton(btnAdmin, false);
            StyleButton(btnViewFav, false);
            StyleButton(btnAddFav, false);
            StyleButton(btnAddRem, false);

            // Каналы
            flpChannels.BackColor = bgMain;
            flpChannels.Padding = new Padding(15, 12, 15, 12);

            // Таблица
            dataGridView1.BackgroundColor = bgMain;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = border;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = bgPanel;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = textMain;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            dataGridView1.ColumnHeadersHeight = 42;

            dataGridView1.DefaultCellStyle.BackColor = bgMain;
            dataGridView1.DefaultCellStyle.ForeColor = textMain;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
            dataGridView1.DefaultCellStyle.SelectionBackColor = accent;
            dataGridView1.DefaultCellStyle.SelectionForeColor = bgMain;
            dataGridView1.DefaultCellStyle.Padding = new Padding(6);
            dataGridView1.RowTemplate.Height = 44;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#14111C");
        }

        private void StyleButton(Button btn, bool isAccent)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 9.5F);
            btn.Padding = new Padding(12, 6, 12, 6);

            if (isAccent)
            {
                btn.BackColor = accent;
                btn.ForeColor = bgMain;
            }
            else
            {
                btn.BackColor = buttonBg;
                btn.ForeColor = textMain;
            }

            // Hover эффекты
            btn.MouseEnter += (s, e) =>
            {
                if (isAccent) btn.BackColor = ColorTranslator.FromHtml("#D4AFC0");
                else btn.BackColor = ColorTranslator.FromHtml("#3A3248");
            };
            btn.MouseLeave += (s, e) =>
            {
                if (isAccent) btn.BackColor = accent;
                else btn.BackColor = buttonBg;
            };
        }

        private void LoadChannels()
        {
            flpChannels.Controls.Clear();
            string query = "SELECT id, name FROM Channels ORDER BY id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int chId = reader.GetInt32(0);
                        string chName = reader.GetString(1);

                        Button btnChannel = new Button();
                        btnChannel.Text = chName;
                        btnChannel.Size = new Size(160, 78);
                        btnChannel.FlatStyle = FlatStyle.Flat;
                        btnChannel.FlatAppearance.BorderSize = 1;
                        btnChannel.FlatAppearance.BorderColor = border;
                        btnChannel.BackColor = buttonBg;
                        btnChannel.ForeColor = textMain;
                        btnChannel.Font = new Font("Segoe UI Semibold", 11F);
                        btnChannel.Cursor = Cursors.Hand;
                        btnChannel.Tag = chId;
                        btnChannel.Margin = new Padding(6);

                        btnChannel.Click += ChannelButton_Click;
                        btnChannel.MouseEnter += (s, e) =>
                        {
                            if (btnChannel != _activeChannelButton)
                                btnChannel.BackColor = ColorTranslator.FromHtml("#3A3248");
                        };
                        btnChannel.MouseLeave += (s, e) =>
                        {
                            if (btnChannel != _activeChannelButton)
                                btnChannel.BackColor = buttonBg;
                        };

                        flpChannels.Controls.Add(btnChannel);
                    }
                    reader.Close();

                    // Автовыбор первого канала
                    if (flpChannels.Controls.Count > 0)
                    {
                        Button firstBtn = (Button)flpChannels.Controls[0];
                        SelectChannel(firstBtn);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки каналов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChannelButton_Click(object sender, EventArgs e)
        {
            SelectChannel((Button)sender);
        }

        private void SelectChannel(Button btn)
        {
            if (_activeChannelButton != null)
            {
                _activeChannelButton.BackColor = buttonBg;
                _activeChannelButton.ForeColor = textMain;
                _activeChannelButton.FlatAppearance.BorderColor = border;
            }

            _activeChannelButton = btn;
            _selectedChannelId = (int)btn.Tag;

            btn.BackColor = accent;
            btn.ForeColor = bgMain;
            btn.FlatAppearance.BorderColor = accent;

            LoadScheduleForChannel();
        }

        private void LoadScheduleForChannel()
        {
            if (_selectedChannelId == 0) return;

            string query = @"
                SELECT 
                    b.id AS [BroadcastID],
                    p.id AS [ProgramID],
                    p.title AS [Передача],
                    p.age_rating AS [Возраст],
                    b.start_time AS [Начало],
                    b.end_time AS [Окончание]
                FROM Broadcasts b
                JOIN TvPrograms p ON b.program_id = p.id
                WHERE b.channel_id = @channelId AND CAST(b.start_time AS DATE) = @date
                ORDER BY b.start_time";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@channelId", _selectedChannelId);
                    adapter.SelectCommand.Parameters.AddWithValue("@date", dtpDate.Value.Date);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns.Count > 0)
                    {
                        dataGridView1.Columns["Начало"].DefaultCellStyle.Format = "HH:mm";
                        dataGridView1.Columns["Окончание"].DefaultCellStyle.Format = "HH:mm";
                        dataGridView1.Columns["BroadcastID"].Visible = false;
                        dataGridView1.Columns["ProgramID"].Visible = false;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        dataGridView1.Columns["Возраст"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dataGridView1.Columns["Начало"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dataGridView1.Columns["Окончание"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки расписания: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLoadSchedule_Click(object sender, EventArgs e)
        {
            if (_selectedChannelId != 0)
                LoadScheduleForChannel();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminForm adminForm = new AdminForm();
            adminForm.ShowDialog();
        }

        private void btnViewFav_Click(object sender, EventArgs e)
        {
            FavoritesForm favForm = new FavoritesForm(this.CurrentUserId);
            favForm.ShowDialog();
        }

        private void btnAddFav_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите передачу!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int programId = (int)dataGridView1.CurrentRow.Cells["ProgramID"].Value;
            string query = @"IF NOT EXISTS (SELECT 1 FROM UserFavoritePrograms WHERE user_id = @userId AND program_id = @programId)
                             BEGIN INSERT INTO UserFavoritePrograms (user_id, program_id) VALUES (@userId, @programId) END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", CurrentUserId);
                    cmd.Parameters.AddWithValue("@programId", programId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Добавлено в избранное!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnAddRem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите передачу!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int broadcastId = (int)dataGridView1.CurrentRow.Cells["BroadcastID"].Value;
            string query = @"IF NOT EXISTS (SELECT 1 FROM UserReminders WHERE user_id = @userId AND broadcast_id = @broadcastId)
                             BEGIN INSERT INTO UserReminders (user_id, broadcast_id, created_at) VALUES (@userId, @broadcastId, SYSDATETIME()) END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", CurrentUserId);
                    cmd.Parameters.AddWithValue("@broadcastId", broadcastId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Напоминание установлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void lblDayOfWeek_Click(object sender, EventArgs e)
        {

        }
    }
}
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TvGuide
{
    public partial class FavoritesForm : Form
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TvGuideDB;Trusted_Connection=True;";
        private int _userId;

        private readonly Color bgMain = ColorTranslator.FromHtml("#0F0C15");
        private readonly Color bgPanel = ColorTranslator.FromHtml("#1A1625");
        private readonly Color accent = ColorTranslator.FromHtml("#C9A0B0");
        private readonly Color textMain = ColorTranslator.FromHtml("#F5E6EE");
        private readonly Color border = ColorTranslator.FromHtml("#3D3345");

        public FavoritesForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            ApplyTheme();
            LoadFavorites();
        }

        private void ApplyTheme()
        {
            this.BackColor = bgMain;
            this.ForeColor = textMain;

            tabControl1.BackColor = bgMain;
            tabPage1.BackColor = bgMain;
            tabPage2.BackColor = bgMain;

            StyleGrid(dataGridViewFavPrograms);
            StyleGrid(dataGridViewReminders);
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = bgMain;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = border;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = bgPanel;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = textMain;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = bgMain;
            dgv.DefaultCellStyle.ForeColor = textMain;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgv.DefaultCellStyle.SelectionBackColor = accent;
            dgv.DefaultCellStyle.SelectionForeColor = bgMain;
            dgv.DefaultCellStyle.Padding = new Padding(6);
            dgv.RowTemplate.Height = 40;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#14111C");
            dgv.RowHeadersVisible = false;
        }

        private void LoadFavorites()
        {
            string queryFav = @"
                SELECT p.title AS [Передача], g.name AS [Жанр], p.description AS [Описание]
                FROM UserFavoritePrograms ufp
                JOIN TvPrograms p ON ufp.program_id = p.id
                JOIN Genres g ON p.genre_id = g.id
                WHERE ufp.user_id = @userId";

            string queryRem = @"
                SELECT c.name AS [Канал], p.title AS [Передача], b.start_time AS [Начало]
                FROM UserReminders ur
                JOIN Broadcasts b ON ur.broadcast_id = b.id
                JOIN TvPrograms p ON b.program_id = p.id
                JOIN Channels c ON b.channel_id = c.id
                WHERE ur.user_id = @userId
                ORDER BY b.start_time";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    SqlDataAdapter adapterFav = new SqlDataAdapter(queryFav, connection);
                    adapterFav.SelectCommand.Parameters.AddWithValue("@userId", _userId);
                    DataTable dtFav = new DataTable();
                    adapterFav.Fill(dtFav);
                    dataGridViewFavPrograms.DataSource = dtFav;

                    SqlDataAdapter adapterRem = new SqlDataAdapter(queryRem, connection);
                    adapterRem.SelectCommand.Parameters.AddWithValue("@userId", _userId);
                    DataTable dtRem = new DataTable();
                    adapterRem.Fill(dtRem);
                    dataGridViewReminders.DataSource = dtRem;

                    if (dataGridViewReminders.Columns.Count > 0)
                        dataGridViewReminders.Columns["Начало"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки избранного: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
namespace TvGuide
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPrograms = new System.Windows.Forms.TabPage();
            this.tabChannels = new System.Windows.Forms.TabPage();
            this.tabGenres = new System.Windows.Forms.TabPage();
            this.tabBroadcasts = new System.Windows.Forms.TabPage();

            // --- Вкладка 1: Передачи ---
            this.lblProgTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.cmbGenre = new System.Windows.Forms.ComboBox();
            this.btnAddProgram = new System.Windows.Forms.Button();

            // --- Вкладка 2: Каналы ---
            this.lblChanTitle = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtChannelName = new System.Windows.Forms.TextBox();
            this.txtChannelDesc = new System.Windows.Forms.TextBox();
            this.btnAddChannel = new System.Windows.Forms.Button();

            // --- Вкладка 3: Жанры ---
            this.lblGenreTitle = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtGenreName = new System.Windows.Forms.TextBox();
            this.btnAddGenre = new System.Windows.Forms.Button();

            // --- Вкладка 4: Расписание ---
            this.lblBroadTitle = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbChannel = new System.Windows.Forms.ComboBox();
            this.cmbProgram = new System.Windows.Forms.ComboBox();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnAddBroadcast = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            this.tabPrograms.SuspendLayout();
            this.tabChannels.SuspendLayout();
            this.tabGenres.SuspendLayout();
            this.tabBroadcasts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Controls.Add(this.tabGenres);
            this.tabControl.Controls.Add(this.tabPrograms);
            this.tabControl.Controls.Add(this.tabChannels);
            this.tabControl.Controls.Add(this.tabBroadcasts);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(480, 480);
            this.tabControl.TabIndex = 0;

            // ================= ВКЛАДКА 1: ПЕРЕДАЧИ =================
            this.tabPrograms.Controls.Add(this.btnAddProgram);
            this.tabPrograms.Controls.Add(this.cmbGenre);
            this.tabPrograms.Controls.Add(this.numAge);
            this.tabPrograms.Controls.Add(this.txtDesc);
            this.tabPrograms.Controls.Add(this.txtTitle);
            this.tabPrograms.Controls.Add(this.label4);
            this.tabPrograms.Controls.Add(this.label3);
            this.tabPrograms.Controls.Add(this.label2);
            this.tabPrograms.Controls.Add(this.label1);
            this.tabPrograms.Controls.Add(this.lblProgTitle);
            this.tabPrograms.Location = new System.Drawing.Point(4, 29);
            this.tabPrograms.Name = "tabPrograms";
            this.tabPrograms.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrograms.Size = new System.Drawing.Size(472, 447);
            this.tabPrograms.Text = "Передачи";
            this.tabPrograms.UseVisualStyleBackColor = true;

            this.lblProgTitle.AutoSize = true; this.lblProgTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F); this.lblProgTitle.Location = new System.Drawing.Point(30, 20); this.lblProgTitle.Text = "Новая передача";
            this.label1.AutoSize = true; this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label1.Location = new System.Drawing.Point(33, 70); this.label1.Text = "Название";
            this.txtTitle.Location = new System.Drawing.Point(33, 91); this.txtTitle.Size = new System.Drawing.Size(400, 27);
            this.label2.AutoSize = true; this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label2.Location = new System.Drawing.Point(33, 130); this.label2.Text = "Описание";
            this.txtDesc.Location = new System.Drawing.Point(33, 151); this.txtDesc.Multiline = true; this.txtDesc.Size = new System.Drawing.Size(400, 80);
            this.label3.AutoSize = true; this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label3.Location = new System.Drawing.Point(33, 250); this.label3.Text = "Возраст";
            this.numAge.Location = new System.Drawing.Point(33, 271); this.numAge.Maximum = new decimal(new int[] { 18, 0, 0, 0 }); this.numAge.Size = new System.Drawing.Size(80, 27);
            this.label4.AutoSize = true; this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label4.Location = new System.Drawing.Point(140, 250); this.label4.Text = "Жанр";
            this.cmbGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbGenre.Location = new System.Drawing.Point(140, 271); this.cmbGenre.Size = new System.Drawing.Size(293, 28);
            this.btnAddProgram.Location = new System.Drawing.Point(33, 340); this.btnAddProgram.Size = new System.Drawing.Size(400, 44); this.btnAddProgram.Text = "Добавить передачу"; this.btnAddProgram.Click += new System.EventHandler(this.btnAddProgram_Click);

            // ================= ВКЛАДКА 2: КАНАЛЫ =================
            this.tabChannels.Controls.Add(this.btnAddChannel);
            this.tabChannels.Controls.Add(this.txtChannelDesc);
            this.tabChannels.Controls.Add(this.txtChannelName);
            this.tabChannels.Controls.Add(this.label6);
            this.tabChannels.Controls.Add(this.label5);
            this.tabChannels.Controls.Add(this.lblChanTitle);
            this.tabChannels.Location = new System.Drawing.Point(4, 29);
            this.tabChannels.Name = "tabChannels";
            this.tabChannels.Padding = new System.Windows.Forms.Padding(3);
            this.tabChannels.Size = new System.Drawing.Size(472, 447);
            this.tabChannels.Text = "Каналы";
            this.tabChannels.UseVisualStyleBackColor = true;

            this.lblChanTitle.AutoSize = true; this.lblChanTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F); this.lblChanTitle.Location = new System.Drawing.Point(30, 20); this.lblChanTitle.Text = "Новый канал";
            this.label5.AutoSize = true; this.label5.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label5.Location = new System.Drawing.Point(33, 70); this.label5.Text = "Название канала";
            this.txtChannelName.Location = new System.Drawing.Point(33, 91); this.txtChannelName.Size = new System.Drawing.Size(400, 27);
            this.label6.AutoSize = true; this.label6.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label6.Location = new System.Drawing.Point(33, 130); this.label6.Text = "Описание";
            this.txtChannelDesc.Location = new System.Drawing.Point(33, 151); this.txtChannelDesc.Multiline = true; this.txtChannelDesc.Size = new System.Drawing.Size(400, 80);
            this.btnAddChannel.Location = new System.Drawing.Point(33, 260); this.btnAddChannel.Size = new System.Drawing.Size(400, 44); this.btnAddChannel.Text = "Добавить канал"; this.btnAddChannel.Click += new System.EventHandler(this.btnAddChannel_Click);

            // ================= ВКЛАДКА 3: ЖАНРЫ =================
            this.tabGenres.Controls.Add(this.btnAddGenre);
            this.tabGenres.Controls.Add(this.txtGenreName);
            this.tabGenres.Controls.Add(this.label11);
            this.tabGenres.Controls.Add(this.lblGenreTitle);
            this.tabGenres.Location = new System.Drawing.Point(4, 29);
            this.tabGenres.Name = "tabGenres";
            this.tabGenres.Padding = new System.Windows.Forms.Padding(3);
            this.tabGenres.Size = new System.Drawing.Size(472, 447);
            this.tabGenres.Text = "Жанры";
            this.tabGenres.UseVisualStyleBackColor = true;

            this.lblGenreTitle.AutoSize = true; this.lblGenreTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F); this.lblGenreTitle.Location = new System.Drawing.Point(30, 20); this.lblGenreTitle.Text = "Новый жанр";
            this.label11.AutoSize = true; this.label11.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label11.Location = new System.Drawing.Point(33, 70); this.label11.Text = "Название жанра";
            this.txtGenreName.Location = new System.Drawing.Point(33, 91); this.txtGenreName.Size = new System.Drawing.Size(400, 27);
            this.btnAddGenre.Location = new System.Drawing.Point(33, 150); this.btnAddGenre.Size = new System.Drawing.Size(400, 44); this.btnAddGenre.Text = "Добавить жанр"; this.btnAddGenre.Click += new System.EventHandler(this.btnAddGenre_Click);

            // ================= ВКЛАДКА 4: РАСПИСАНИЕ =================
            this.tabBroadcasts.Controls.Add(this.btnAddBroadcast);
            this.tabBroadcasts.Controls.Add(this.dtpEnd);
            this.tabBroadcasts.Controls.Add(this.dtpStart);
            this.tabBroadcasts.Controls.Add(this.cmbProgram);
            this.tabBroadcasts.Controls.Add(this.cmbChannel);
            this.tabBroadcasts.Controls.Add(this.label10);
            this.tabBroadcasts.Controls.Add(this.label9);
            this.tabBroadcasts.Controls.Add(this.label8);
            this.tabBroadcasts.Controls.Add(this.label7);
            this.tabBroadcasts.Controls.Add(this.lblBroadTitle);
            this.tabBroadcasts.Location = new System.Drawing.Point(4, 29);
            this.tabBroadcasts.Name = "tabBroadcasts";
            this.tabBroadcasts.Padding = new System.Windows.Forms.Padding(3);
            this.tabBroadcasts.Size = new System.Drawing.Size(472, 447);
            this.tabBroadcasts.Text = "Расписание";
            this.tabBroadcasts.UseVisualStyleBackColor = true;

            this.lblBroadTitle.AutoSize = true; this.lblBroadTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F); this.lblBroadTitle.Location = new System.Drawing.Point(30, 20); this.lblBroadTitle.Text = "Добавить в эфир";

            this.label7.AutoSize = true; this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label7.Location = new System.Drawing.Point(33, 70); this.label7.Text = "Канал";
            this.cmbChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbChannel.Location = new System.Drawing.Point(33, 91); this.cmbChannel.Size = new System.Drawing.Size(400, 28);

            this.label8.AutoSize = true; this.label8.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label8.Location = new System.Drawing.Point(33, 130); this.label8.Text = "Передача";
            this.cmbProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbProgram.Location = new System.Drawing.Point(33, 151); this.cmbProgram.Size = new System.Drawing.Size(400, 28);

            this.label9.AutoSize = true; this.label9.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label9.Location = new System.Drawing.Point(33, 190); this.label9.Text = "Начало";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpStart.CustomFormat = "dd.MM.yyyy HH:mm"; this.dtpStart.Location = new System.Drawing.Point(33, 211); this.dtpStart.Size = new System.Drawing.Size(190, 27);

            this.label10.AutoSize = true; this.label10.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.label10.Location = new System.Drawing.Point(243, 190); this.label10.Text = "Конец";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom; this.dtpEnd.CustomFormat = "dd.MM.yyyy HH:mm"; this.dtpEnd.Location = new System.Drawing.Point(243, 211); this.dtpEnd.Size = new System.Drawing.Size(190, 27);

            this.btnAddBroadcast.Location = new System.Drawing.Point(33, 270); this.btnAddBroadcast.Size = new System.Drawing.Size(400, 44); this.btnAddBroadcast.Text = "Запланировать эфир"; this.btnAddBroadcast.Click += new System.EventHandler(this.btnAddBroadcast_Click);

            // AdminForm
            this.ClientSize = new System.Drawing.Size(480, 480);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Панель администратора";
            this.Load += new System.EventHandler(this.AdminForm_Load);

            this.tabControl.ResumeLayout(false);
            this.tabPrograms.ResumeLayout(false);
            this.tabPrograms.PerformLayout();
            this.tabChannels.ResumeLayout(false);
            this.tabChannels.PerformLayout();
            this.tabGenres.ResumeLayout(false);
            this.tabGenres.PerformLayout();
            this.tabBroadcasts.ResumeLayout(false);
            this.tabBroadcasts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPrograms;
        private System.Windows.Forms.TabPage tabChannels;
        private System.Windows.Forms.TabPage tabGenres;
        private System.Windows.Forms.TabPage tabBroadcasts;

        private System.Windows.Forms.Label lblProgTitle, label1, label2, label3, label4;
        private System.Windows.Forms.TextBox txtTitle, txtDesc;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.ComboBox cmbGenre;
        private System.Windows.Forms.Button btnAddProgram;

        private System.Windows.Forms.Label lblChanTitle, label5, label6;
        private System.Windows.Forms.TextBox txtChannelName, txtChannelDesc;
        private System.Windows.Forms.Button btnAddChannel;

        private System.Windows.Forms.Label lblGenreTitle, label11;
        private System.Windows.Forms.TextBox txtGenreName;
        private System.Windows.Forms.Button btnAddGenre;

        private System.Windows.Forms.Label lblBroadTitle, label7, label8, label9, label10;
        private System.Windows.Forms.ComboBox cmbChannel, cmbProgram;
        private System.Windows.Forms.DateTimePicker dtpStart, dtpEnd;
        private System.Windows.Forms.Button btnAddBroadcast;
    }
}
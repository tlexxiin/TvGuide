namespace TvGuide
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnAddRem = new System.Windows.Forms.Button();
            this.btnAddFav = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnViewFav = new System.Windows.Forms.Button();
            this.btnLoadSchedule = new System.Windows.Forms.Button();
            this.lblDayOfWeek = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.flpChannels = new System.Windows.Forms.FlowLayoutPanel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblUser);
            this.pnlTop.Controls.Add(this.btnAddRem);
            this.pnlTop.Controls.Add(this.btnAddFav);
            this.pnlTop.Controls.Add(this.btnAdmin);
            this.pnlTop.Controls.Add(this.btnViewFav);
            this.pnlTop.Controls.Add(this.btnLoadSchedule);
            this.pnlTop.Controls.Add(this.lblDayOfWeek);
            this.pnlTop.Controls.Add(this.dtpDate);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 70);
            this.pnlTop.TabIndex = 0;
            // 
            // lblUser
            // 
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUser.Location = new System.Drawing.Point(530, 25);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(70, 23);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "👤 user";
            // 
            // btnAddRem
            // 
            this.btnAddRem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddRem.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.4F);
            this.btnAddRem.Location = new System.Drawing.Point(750, 3);
            this.btnAddRem.Name = "btnAddRem";
            this.btnAddRem.Size = new System.Drawing.Size(120, 56);
            this.btnAddRem.TabIndex = 1;
            this.btnAddRem.Text = "⏰ Напомнить";
            this.btnAddRem.Click += new System.EventHandler(this.btnAddRem_Click);
            // 
            // btnAddFav
            // 
            this.btnAddFav.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddFav.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.4F);
            this.btnAddFav.Location = new System.Drawing.Point(620, 3);
            this.btnAddFav.Name = "btnAddFav";
            this.btnAddFav.Size = new System.Drawing.Size(120, 56);
            this.btnAddFav.TabIndex = 2;
            this.btnAddFav.Text = "★ В избранное";
            this.btnAddFav.Click += new System.EventHandler(this.btnAddFav_Click);
            // 
            // btnAdmin
            // 
            this.btnAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.4F);
            this.btnAdmin.Location = new System.Drawing.Point(1026, 4);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(150, 54);
            this.btnAdmin.TabIndex = 3;
            this.btnAdmin.Text = "⚙ Админ-панель";
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // btnViewFav
            // 
            this.btnViewFav.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewFav.Font = new System.Drawing.Font("Microsoft Sans Serif", 5.4F);
            this.btnViewFav.Location = new System.Drawing.Point(880, 3);
            this.btnViewFav.Name = "btnViewFav";
            this.btnViewFav.Size = new System.Drawing.Size(140, 56);
            this.btnViewFav.TabIndex = 4;
            this.btnViewFav.Text = "★ Моё избранное";
            this.btnViewFav.Click += new System.EventHandler(this.btnViewFav_Click);
            // 
            // btnLoadSchedule
            // 
            this.btnLoadSchedule.Location = new System.Drawing.Point(339, 25);
            this.btnLoadSchedule.Name = "btnLoadSchedule";
            this.btnLoadSchedule.Size = new System.Drawing.Size(110, 34);
            this.btnLoadSchedule.TabIndex = 5;
            this.btnLoadSchedule.Text = "Обновить";
            this.btnLoadSchedule.Click += new System.EventHandler(this.btnLoadSchedule_Click);
            // 
            // lblDayOfWeek
            // 
            this.lblDayOfWeek.AutoSize = true;
            this.lblDayOfWeek.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblDayOfWeek.Location = new System.Drawing.Point(166, 18);
            this.lblDayOfWeek.Name = "lblDayOfWeek";
            this.lblDayOfWeek.Size = new System.Drawing.Size(167, 32);
            this.lblDayOfWeek.TabIndex = 6;
            this.lblDayOfWeek.Text = "Понедельник";
            this.lblDayOfWeek.Click += new System.EventHandler(this.lblDayOfWeek_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 25);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(140, 32);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // flpChannels
            // 
            this.flpChannels.AutoScroll = true;
            this.flpChannels.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpChannels.Location = new System.Drawing.Point(0, 70);
            this.flpChannels.Name = "flpChannels";
            this.flpChannels.Size = new System.Drawing.Size(1200, 110);
            this.flpChannels.TabIndex = 1;
            this.flpChannels.WrapContents = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1200, 470);
            this.dataGridView1.TabIndex = 2;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.flpChannels);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart TV Guide";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDayOfWeek;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLoadSchedule;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnViewFav;
        private System.Windows.Forms.Button btnAddFav;
        private System.Windows.Forms.Button btnAddRem;
        private System.Windows.Forms.FlowLayoutPanel flpChannels;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
namespace TvGuide
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dataGridViewFavPrograms = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dataGridViewReminders = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFavPrograms)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReminders)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 480);
            this.tabControl1.TabIndex = 0;

            // tabPage1
            this.tabPage1.Controls.Add(this.dataGridViewFavPrograms);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(8);
            this.tabPage1.Size = new System.Drawing.Size(792, 447);
            this.tabPage1.Text = "★ Любимые передачи";
            this.tabPage1.UseVisualStyleBackColor = true;

            // dataGridViewFavPrograms
            this.dataGridViewFavPrograms.AllowUserToAddRows = false;
            this.dataGridViewFavPrograms.AllowUserToDeleteRows = false;
            this.dataGridViewFavPrograms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewFavPrograms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewFavPrograms.Location = new System.Drawing.Point(8, 8);
            this.dataGridViewFavPrograms.Name = "dataGridViewFavPrograms";
            this.dataGridViewFavPrograms.ReadOnly = true;
            this.dataGridViewFavPrograms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewFavPrograms.Size = new System.Drawing.Size(776, 431);
            this.dataGridViewFavPrograms.TabIndex = 0;

            // tabPage2
            this.tabPage2.Controls.Add(this.dataGridViewReminders);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(8);
            this.tabPage2.Size = new System.Drawing.Size(792, 447);
            this.tabPage2.Text = "⏰ Мои напоминания";
            this.tabPage2.UseVisualStyleBackColor = true;

            // dataGridViewReminders
            this.dataGridViewReminders.AllowUserToAddRows = false;
            this.dataGridViewReminders.AllowUserToDeleteRows = false;
            this.dataGridViewReminders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewReminders.Location = new System.Drawing.Point(8, 8);
            this.dataGridViewReminders.Name = "dataGridViewReminders";
            this.dataGridViewReminders.ReadOnly = true;
            this.dataGridViewReminders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewReminders.Size = new System.Drawing.Size(776, 431);
            this.dataGridViewReminders.TabIndex = 0;

            // FavoritesForm
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Name = "FavoritesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Моё избранное";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFavPrograms)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReminders)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dataGridViewFavPrograms;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridViewReminders;
    }
}
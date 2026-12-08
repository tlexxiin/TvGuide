namespace TvGuide
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGoToRegister = new System.Windows.Forms.Button();
            this.btnForgotPassword = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.Location = new System.Drawing.Point(50, 30);
            this.lblTitle.Text = "Smart TV Guide";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location = new System.Drawing.Point(55, 70);
            this.lblSubtitle.Text = "Войдите в свой аккаунт";

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label1.Location = new System.Drawing.Point(55, 120);
            this.label1.Text = "Логин";

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(55, 142);
            this.txtUsername.Size = new System.Drawing.Size(280, 27);

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.label2.Location = new System.Drawing.Point(55, 185);
            this.label2.Text = "Пароль";

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(55, 207);
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Size = new System.Drawing.Size(280, 27);

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(55, 260);
            this.btnLogin.Size = new System.Drawing.Size(280, 42);
            this.btnLogin.Text = "Войти";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnGoToRegister
            this.btnGoToRegister.Location = new System.Drawing.Point(55, 320);
            this.btnGoToRegister.Size = new System.Drawing.Size(280, 28);
            this.btnGoToRegister.Text = "Нет аккаунта? Зарегистрироваться";
            this.btnGoToRegister.Click += new System.EventHandler(this.btnGoToRegister_Click);

            // btnForgotPassword
            this.btnForgotPassword.Location = new System.Drawing.Point(55, 350);
            this.btnForgotPassword.Size = new System.Drawing.Size(280, 28);
            this.btnForgotPassword.Text = "Забыли пароль?";
            this.btnForgotPassword.Click += new System.EventHandler(this.btnForgotPassword_Click);

            // LoginForm
            this.ClientSize = new System.Drawing.Size(390, 410);
            this.Controls.Add(this.btnForgotPassword);
            this.Controls.Add(this.btnGoToRegister);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGoToRegister;
        private System.Windows.Forms.Button btnForgotPassword;
    }
}
namespace AluminyumTesisi.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlCard = new Panel();
            lblLogo = new Label();
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnExit = new Button();
            lblInfo = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // pnlCard  (ortadaki beyaz giriş kartı)
            //
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblLogo);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(btnExit);
            pnlCard.Controls.Add(lblInfo);
            pnlCard.Location = new Point(40, 36);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(380, 448);
            pnlCard.TabIndex = 0;
            //
            // lblLogo
            //
            lblLogo.Font = new Font("Bahnschrift", 24F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(37, 99, 235);
            lblLogo.Location = new Point(0, 28);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(380, 44);
            lblLogo.Text = "AlüTesis";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Bahnschrift", 10F);
            lblTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTitle.Location = new Point(0, 74);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 22);
            lblTitle.Text = "Factory Automation System - User Login";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Bahnschrift", 9.5F);
            lblUsername.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsername.Location = new Point(36, 120);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Bahnschrift", 12F);
            txtUsername.ForeColor = Color.FromArgb(15, 23, 42);
            txtUsername.Location = new Point(36, 142);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(296, 27);
            txtUsername.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Bahnschrift", 9.5F);
            lblPassword.ForeColor = Color.FromArgb(100, 116, 139);
            lblPassword.Location = new Point(36, 186);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Bahnschrift", 12F);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(36, 208);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(296, 27);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            //
            // chkShowPassword
            //
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Bahnschrift", 9.5F);
            chkShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            chkShowPassword.Location = new Point(36, 246);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(36, 286);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(296, 44);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Log In";
            btnLogin.Click += btnLogin_Click;
            //
            // btnExit
            //
            btnExit.Location = new Point(36, 340);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(296, 40);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.Click += btnExit_Click;
            //
            // lblInfo  (hatalı giriş / kilit mesajı)
            //
            lblInfo.Font = new Font("Bahnschrift", 9.5F, FontStyle.Bold);
            lblInfo.ForeColor = Color.FromArgb(220, 38, 38);
            lblInfo.Location = new Point(0, 392);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(380, 40);
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // errorProvider1
            //
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            //
            // LoginForm
            //
            AcceptButton = btnLogin;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(245, 247, 250);
            CancelButton = btnExit;
            ClientSize = new Size(460, 520);
            Controls.Add(pnlCard);
            Font = new Font("Bahnschrift", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AlüTesis - Login";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblInfo;
        private ErrorProvider errorProvider1;
    }
}

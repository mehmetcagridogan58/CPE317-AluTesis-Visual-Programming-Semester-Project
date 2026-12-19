namespace AluminyumTesisi.Pages
{
    partial class WorkersPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlGridCard = new Panel();
            dgvWorkers = new DataGridView();
            pnlRight = new Panel();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblFormSub = new Label();
            btnDelete = new Button();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            chkActive = new CheckBox();
            btnUpdate = new Button();
            btnClear = new Button();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkers).BeginInit();

            pnlRight.SuspendLayout();
            pnlFormCard.SuspendLayout();
            SuspendLayout();
            //
            // pnlGridCard  (liste kartı)
            //
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Controls.Add(dgvWorkers);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(1);
            //
            // dgvWorkers
            //
            dgvWorkers.AllowUserToAddRows = false;
            dgvWorkers.AllowUserToDeleteRows = false;
            dgvWorkers.AllowUserToResizeRows = false;
            dgvWorkers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkers.BackgroundColor = Color.White;
            dgvWorkers.BorderStyle = BorderStyle.None;
            dgvWorkers.Dock = DockStyle.Fill;
            dgvWorkers.MultiSelect = false;
            dgvWorkers.Name = "dgvWorkers";
            dgvWorkers.ReadOnly = true;
            dgvWorkers.RowHeadersVisible = false;
            dgvWorkers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkers.CellClick += dgvWorkers_CellClick;
            //
            // pnlRight
            //
            pnlRight.Controls.Add(pnlFormCard);
            pnlRight.Controls.Add(btnDelete);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(342, 560);
            //
            // pnlFormCard  (ekleme formu kartı)
            //
            pnlFormCard.BackColor = Color.White;
            pnlFormCard.Controls.Add(lblFormTitle);
            pnlFormCard.Controls.Add(lblFormSub);
            pnlFormCard.Controls.Add(lblUsername);
            pnlFormCard.Controls.Add(txtUsername);
            pnlFormCard.Controls.Add(lblFullName);
            pnlFormCard.Controls.Add(txtFullName);
            pnlFormCard.Controls.Add(lblPassword);
            pnlFormCard.Controls.Add(txtPassword);
            pnlFormCard.Controls.Add(lblRole);
            pnlFormCard.Controls.Add(cmbRole);
            pnlFormCard.Controls.Add(chkActive);
            pnlFormCard.Controls.Add(btnAdd);
            pnlFormCard.Controls.Add(btnUpdate);
            pnlFormCard.Controls.Add(btnClear);
            pnlFormCard.Location = new Point(22, 0);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Size = new Size(320, 470);
            //
            // lblFormTitle
            //
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new Point(18, 18);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Text = "New User";
            //
            // lblFormSub
            //
            lblFormSub.AutoSize = true;
            lblFormSub.Font = new Font("Bahnschrift", 9F);
            lblFormSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblFormSub.Location = new Point(20, 44);
            lblFormSub.Name = "lblFormSub";
            lblFormSub.Text = "Create a manager or worker account";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Bahnschrift", 9.5F);
            lblUsername.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsername.Location = new Point(20, 74);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Bahnschrift", 10.5F);
            txtUsername.ForeColor = Color.FromArgb(15, 23, 42);
            txtUsername.Location = new Point(20, 96);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(280, 28);
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Bahnschrift", 9.5F);
            lblFullName.ForeColor = Color.FromArgb(100, 116, 139);
            lblFullName.Location = new Point(20, 140);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full Name";
            //
            // txtFullName
            //
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Bahnschrift", 10.5F);
            txtFullName.ForeColor = Color.FromArgb(15, 23, 42);
            txtFullName.Location = new Point(20, 162);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(280, 28);
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Bahnschrift", 9.5F);
            lblPassword.ForeColor = Color.FromArgb(100, 116, 139);
            lblPassword.Location = new Point(20, 206);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password (at least 6 characters)";
            //
            // txtPassword
            //
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Bahnschrift", 10.5F);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(20, 228);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 28);
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Bahnschrift", 9.5F);
            lblRole.ForeColor = Color.FromArgb(100, 116, 139);
            lblRole.Location = new Point(20, 272);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";
            //
            // cmbRole
            //
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Items.AddRange(new object[] { "Worker", "Admin" });
            cmbRole.Font = new Font("Bahnschrift", 10.5F);
            cmbRole.ForeColor = Color.FromArgb(15, 23, 42);
            cmbRole.Location = new Point(20, 294);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(280, 28);
            //
            // btnAdd
            //
            btnAdd.Location = new Point(20, 372);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 40);
            btnAdd.Text = "+  Add";
            btnAdd.Click += btnAdd_Click;
            //
            // chkActive  (pasif kullanıcı giriş yapamaz)
            //
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Cursor = Cursors.Hand;
            chkActive.Font = new Font("Bahnschrift", 10F);
            chkActive.ForeColor = Color.FromArgb(15, 23, 42);
            chkActive.Location = new Point(20, 334);
            chkActive.Name = "chkActive";
            chkActive.Text = "Active (can log in)";
            //
            // btnUpdate  (seçili kullanıcıyı günceller)
            //
            btnUpdate.Location = new Point(164, 372);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(136, 40);
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnClear  (formu boşaltıp "yeni kullanıcı" moduna döner)
            //
            btnClear.Location = new Point(20, 420);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(280, 32);
            btnClear.Text = "Clear Form";
            btnClear.Click += btnClear_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(22, 486);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(320, 40);
            btnDelete.Text = "Delete Selected User";
            btnDelete.Click += btnDelete_Click;
            //
            // WorkersPage
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlRight);
            Font = new Font("Bahnschrift", 9.5F);
            Name = "WorkersPage";
            Size = new Size(980, 560);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWorkers).EndInit();

            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            pnlRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGridCard;
        private DataGridView dgvWorkers;
        private Panel pnlRight;
        private Panel pnlFormCard;
        private Label lblFormTitle;
        private Label lblFormSub;
        private Button btnDelete;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cmbRole;
        private Button btnAdd;
        private CheckBox chkActive;
        private Button btnUpdate;
        private Button btnClear;
    }
}

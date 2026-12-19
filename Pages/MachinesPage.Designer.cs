namespace AluminyumTesisi.Pages
{
    partial class MachinesPage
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
            dgvMachines = new DataGridView();
            pnlRight = new Panel();
            pnlFormCard = new Panel();
            lblFormTitle = new Label();
            lblFormSub = new Label();
            btnDelete = new Button();
            lblCode = new Label();
            txtCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblMaxTemp = new Label();
            numMaxTemp = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMachines).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxTemp).BeginInit();
            pnlRight.SuspendLayout();
            pnlFormCard.SuspendLayout();
            SuspendLayout();
            //
            // pnlGridCard  (liste kartı)
            //
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Controls.Add(dgvMachines);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Padding = new Padding(1);
            //
            // dgvMachines
            //
            dgvMachines.AllowUserToAddRows = false;
            dgvMachines.AllowUserToDeleteRows = false;
            dgvMachines.AllowUserToResizeRows = false;
            dgvMachines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMachines.BackgroundColor = Color.White;
            dgvMachines.BorderStyle = BorderStyle.None;
            dgvMachines.Dock = DockStyle.Fill;
            dgvMachines.MultiSelect = false;
            dgvMachines.Name = "dgvMachines";
            dgvMachines.ReadOnly = true;
            dgvMachines.RowHeadersVisible = false;
            dgvMachines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMachines.CellClick += dgvMachines_CellClick;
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
            pnlFormCard.Controls.Add(lblCode);
            pnlFormCard.Controls.Add(txtCode);
            pnlFormCard.Controls.Add(lblName);
            pnlFormCard.Controls.Add(txtName);
            pnlFormCard.Controls.Add(lblType);
            pnlFormCard.Controls.Add(cmbType);
            pnlFormCard.Controls.Add(lblMaxTemp);
            pnlFormCard.Controls.Add(numMaxTemp);
            pnlFormCard.Controls.Add(btnAdd);
            pnlFormCard.Controls.Add(btnUpdate);
            pnlFormCard.Controls.Add(btnClear);
            pnlFormCard.Location = new Point(22, 0);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Size = new Size(320, 440);
            //
            // lblFormTitle
            //
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new Point(18, 18);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Text = "New Machine";
            //
            // lblFormSub
            //
            lblFormSub.AutoSize = true;
            lblFormSub.Font = new Font("Bahnschrift", 9F);
            lblFormSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblFormSub.Location = new Point(20, 44);
            lblFormSub.Name = "lblFormSub";
            lblFormSub.Text = "Add a new machine to the plant";
            //
            // lblCode
            //
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Bahnschrift", 9.5F);
            lblCode.ForeColor = Color.FromArgb(100, 116, 139);
            lblCode.Location = new Point(20, 74);
            lblCode.Name = "lblCode";
            lblCode.Text = "Machine Code (e.g. KRS-01)";
            //
            // txtCode
            //
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Bahnschrift", 10.5F);
            txtCode.ForeColor = Color.FromArgb(15, 23, 42);
            txtCode.Location = new Point(20, 96);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(280, 28);
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Bahnschrift", 9.5F);
            lblName.ForeColor = Color.FromArgb(100, 116, 139);
            lblName.Location = new Point(20, 140);
            lblName.Name = "lblName";
            lblName.Text = "Machine Name";
            //
            // txtName
            //
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Bahnschrift", 10.5F);
            txtName.ForeColor = Color.FromArgb(15, 23, 42);
            txtName.Location = new Point(20, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(280, 28);
            //
            // lblType
            //
            lblType.AutoSize = true;
            lblType.Font = new Font("Bahnschrift", 9.5F);
            lblType.ForeColor = Color.FromArgb(100, 116, 139);
            lblType.Location = new Point(20, 206);
            lblType.Name = "lblType";
            lblType.Text = "Machine Type";
            //
            // cmbType
            //
            cmbType.DropDownStyle = ComboBoxStyle.DropDown;
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.Items.AddRange(new object[] { "Furnace", "Casting", "Press", "Cooling" });
            cmbType.Font = new Font("Bahnschrift", 10.5F);
            cmbType.ForeColor = Color.FromArgb(15, 23, 42);
            cmbType.Location = new Point(20, 228);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(280, 28);
            //
            // lblMaxTemp
            //
            lblMaxTemp.AutoSize = true;
            lblMaxTemp.Font = new Font("Bahnschrift", 9.5F);
            lblMaxTemp.ForeColor = Color.FromArgb(100, 116, 139);
            lblMaxTemp.Location = new Point(20, 272);
            lblMaxTemp.Name = "lblMaxTemp";
            lblMaxTemp.Text = "Max Temperature (°C)";
            //
            // numMaxTemp
            //
            numMaxTemp.BorderStyle = BorderStyle.FixedSingle;
            numMaxTemp.DecimalPlaces = 1;
            numMaxTemp.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numMaxTemp.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxTemp.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numMaxTemp.Font = new Font("Bahnschrift", 10.5F);
            numMaxTemp.ForeColor = Color.FromArgb(15, 23, 42);
            numMaxTemp.Location = new Point(20, 294);
            numMaxTemp.Name = "numMaxTemp";
            numMaxTemp.Size = new Size(280, 28);
            //
            // btnAdd
            //
            btnAdd.Location = new Point(20, 344);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(136, 40);
            btnAdd.Text = "+  Add";
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdate  (seçili makineyi günceller, sadece Admin)
            //
            btnUpdate.Location = new Point(164, 344);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(136, 40);
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnClear  (formu boşaltıp "yeni makine" moduna döner)
            //
            btnClear.Location = new Point(20, 392);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(280, 32);
            btnClear.Text = "Clear Form";
            btnClear.Click += btnClear_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(22, 456);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(320, 40);
            btnDelete.Text = "Delete Selected Machine";
            btnDelete.Click += btnDelete_Click;
            //
            // MachinesPage
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlRight);
            Font = new Font("Bahnschrift", 9.5F);
            Name = "MachinesPage";
            Size = new Size(980, 560);
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMachines).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxTemp).EndInit();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            pnlRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGridCard;
        private DataGridView dgvMachines;
        private Panel pnlRight;
        private Panel pnlFormCard;
        private Label lblFormTitle;
        private Label lblFormSub;
        private Button btnDelete;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblName;
        private TextBox txtName;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblMaxTemp;
        private NumericUpDown numMaxTemp;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
    }
}

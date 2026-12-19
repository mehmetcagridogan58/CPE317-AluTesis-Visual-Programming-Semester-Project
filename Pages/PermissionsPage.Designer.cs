namespace AluminyumTesisi.Pages
{
    partial class PermissionsPage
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
            pnlUsersCard = new Panel();
            lstUsers = new ListBox();
            lblUsersSub = new Label();
            lblUsersTitle = new Label();
            pnlSpacer = new Panel();
            pnlPermCard = new Panel();
            dgvPerms = new DataGridView();
            pnlPermHeader = new Panel();
            lblPermTitle = new Label();
            lblPermSub = new Label();
            pnlPermFooter = new Panel();
            btnSave = new Button();
            btnUndo = new Button();
            lblDirty = new Label();
            pnlUsersCard.SuspendLayout();
            pnlPermCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerms).BeginInit();
            pnlPermHeader.SuspendLayout();
            pnlPermFooter.SuspendLayout();
            SuspendLayout();
            //
            // pnlUsersCard  (soldaki işçi listesi kartı)
            //
            pnlUsersCard.BackColor = Color.White;
            pnlUsersCard.Controls.Add(lstUsers);
            pnlUsersCard.Controls.Add(lblUsersSub);
            pnlUsersCard.Controls.Add(lblUsersTitle);
            pnlUsersCard.Dock = DockStyle.Left;
            pnlUsersCard.Name = "pnlUsersCard";
            pnlUsersCard.Padding = new Padding(12, 0, 12, 12);
            pnlUsersCard.Size = new Size(280, 560);
            //
            // lblUsersTitle
            //
            lblUsersTitle.Dock = DockStyle.Top;
            lblUsersTitle.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
            lblUsersTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsersTitle.Name = "lblUsersTitle";
            lblUsersTitle.Padding = new Padding(4, 14, 0, 0);
            lblUsersTitle.Size = new Size(256, 42);
            lblUsersTitle.Text = "Workers";
            //
            // lblUsersSub
            //
            lblUsersSub.Dock = DockStyle.Top;
            lblUsersSub.Font = new Font("Bahnschrift", 9F);
            lblUsersSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblUsersSub.Name = "lblUsersSub";
            lblUsersSub.Padding = new Padding(4, 0, 0, 0);
            lblUsersSub.Size = new Size(256, 30);
            lblUsersSub.Text = "Select a worker to edit permissions";
            //
            // lstUsers
            //
            lstUsers.BorderStyle = BorderStyle.None;
            lstUsers.Dock = DockStyle.Fill;
            lstUsers.DrawMode = DrawMode.OwnerDrawFixed;
            lstUsers.Font = new Font("Bahnschrift", 10.5F);
            lstUsers.IntegralHeight = false;
            lstUsers.ItemHeight = 52;
            lstUsers.Name = "lstUsers";
            lstUsers.DrawItem += lstUsers_DrawItem;
            lstUsers.SelectedIndexChanged += lstUsers_SelectedIndexChanged;
            //
            // pnlSpacer
            //
            pnlSpacer.Dock = DockStyle.Left;
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(20, 560);
            //
            // pnlPermCard  (sağdaki yetki tablosu kartı)
            //
            pnlPermCard.BackColor = Color.White;
            pnlPermCard.Controls.Add(dgvPerms);
            pnlPermCard.Controls.Add(pnlPermFooter);
            pnlPermCard.Controls.Add(pnlPermHeader);
            pnlPermCard.Dock = DockStyle.Fill;
            pnlPermCard.Name = "pnlPermCard";
            pnlPermCard.Padding = new Padding(1);
            //
            // pnlPermHeader
            //
            pnlPermHeader.Controls.Add(lblPermTitle);
            pnlPermHeader.Controls.Add(lblPermSub);
            pnlPermHeader.Dock = DockStyle.Top;
            pnlPermHeader.Name = "pnlPermHeader";
            pnlPermHeader.Size = new Size(678, 76);
            //
            // lblPermTitle
            //
            lblPermTitle.AutoSize = true;
            lblPermTitle.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
            lblPermTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPermTitle.Location = new Point(18, 14);
            lblPermTitle.Name = "lblPermTitle";
            lblPermTitle.Text = "Machine Permissions";
            //
            // lblPermSub
            //
            lblPermSub.AutoSize = true;
            lblPermSub.Font = new Font("Bahnschrift", 9F);
            lblPermSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblPermSub.Location = new Point(20, 44);
            lblPermSub.Name = "lblPermSub";
            lblPermSub.Text = "Access: can see and start/stop the machine.   Chart: can open the machine's chart.";
            //
            // dgvPerms
            //
            dgvPerms.AllowUserToAddRows = false;
            dgvPerms.AllowUserToDeleteRows = false;
            dgvPerms.AllowUserToResizeRows = false;
            dgvPerms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPerms.BackgroundColor = Color.White;
            dgvPerms.BorderStyle = BorderStyle.None;
            dgvPerms.Dock = DockStyle.Fill;
            dgvPerms.MultiSelect = false;
            dgvPerms.Name = "dgvPerms";
            dgvPerms.RowHeadersVisible = false;
            dgvPerms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerms.CurrentCellDirtyStateChanged += dgvPerms_CurrentCellDirtyStateChanged;
            dgvPerms.CellValueChanged += dgvPerms_CellValueChanged;
            dgvPerms.DataBindingComplete += dgvPerms_DataBindingComplete;
            //
            // pnlPermFooter
            //
            pnlPermFooter.Controls.Add(lblDirty);
            pnlPermFooter.Controls.Add(btnUndo);
            pnlPermFooter.Controls.Add(btnSave);
            pnlPermFooter.Dock = DockStyle.Bottom;
            pnlPermFooter.Name = "pnlPermFooter";
            pnlPermFooter.Size = new Size(678, 68);
            //
            // lblDirty  (kaydedilmemiş değişiklik uyarısı)
            //
            lblDirty.AutoSize = true;
            lblDirty.Font = new Font("Bahnschrift", 9.5F, FontStyle.Bold);
            lblDirty.ForeColor = Color.FromArgb(217, 119, 6);
            lblDirty.Location = new Point(18, 25);
            lblDirty.Name = "lblDirty";
            lblDirty.Text = "There are unsaved changes";
            lblDirty.Visible = false;
            //
            // btnUndo
            //
            btnUndo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUndo.Location = new Point(338, 14);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(150, 40);
            btnUndo.TabIndex = 1;
            btnUndo.Text = "Undo";
            btnUndo.Click += btnUndo_Click;
            //
            // btnSave
            //
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(500, 14);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save Permissions";
            btnSave.Click += btnSave_Click;
            //
            // PermissionsPage
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(pnlPermCard);
            Controls.Add(pnlSpacer);
            Controls.Add(pnlUsersCard);
            Font = new Font("Bahnschrift", 9.5F);
            Name = "PermissionsPage";
            Size = new Size(980, 560);
            pnlUsersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPerms).EndInit();
            pnlPermHeader.ResumeLayout(false);
            pnlPermHeader.PerformLayout();
            pnlPermFooter.ResumeLayout(false);
            pnlPermFooter.PerformLayout();
            pnlPermCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUsersCard;
        private ListBox lstUsers;
        private Label lblUsersSub;
        private Label lblUsersTitle;
        private Panel pnlSpacer;
        private Panel pnlPermCard;
        private DataGridView dgvPerms;
        private Panel pnlPermHeader;
        private Label lblPermTitle;
        private Label lblPermSub;
        private Panel pnlPermFooter;
        private Button btnSave;
        private Button btnUndo;
        private Label lblDirty;
    }
}

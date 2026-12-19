namespace AluminyumTesisi.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            lblLogo = new Label();
            lblLogoSub = new Label();
            lblMenuHeader = new Label();
            menuNav = new MenuStrip();
            mnuAutomation = new ToolStripMenuItem();
            mnuWorkers = new ToolStripMenuItem();
            mnuMachines = new ToolStripMenuItem();
            mnuPermissions = new ToolStripMenuItem();
            pnlTopbar = new Panel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            lblClock = new Label();
            lblDate = new Label();
            pnlProfileCard = new Panel();
            picProfileSmall = new PictureBox();
            lblCardName = new Label();
            lblCardRole = new Label();
            lblChevron = new Label();
            pnlProfileMenu = new Panel();
            picProfileLarge = new PictureBox();
            lblMenuName = new Label();
            lblMenuUsername = new Label();
            lblMenuRole = new Label();
            btnChangePhoto = new Button();
            btnLogout = new Button();
            pnlContent = new Panel();
            clockTimer = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            menuNav.SuspendLayout();
            pnlTopbar.SuspendLayout();
            pnlProfileCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfileSmall).BeginInit();
            pnlProfileMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfileLarge).BeginInit();
            SuspendLayout();
            //
            // pnlSidebar  (sol dikey menü)
            //
            pnlSidebar.BackColor = Color.White;
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(lblLogoSub);
            pnlSidebar.Controls.Add(lblMenuHeader);
            pnlSidebar.Controls.Add(menuNav);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 760);
            pnlSidebar.TabIndex = 0;
            //
            // lblLogo
            //
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Bahnschrift", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(37, 99, 235);
            lblLogo.Location = new Point(22, 20);
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "AlüTesis";
            //
            // lblLogoSub
            //
            lblLogoSub.AutoSize = true;
            lblLogoSub.Font = new Font("Bahnschrift", 9F);
            lblLogoSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblLogoSub.Location = new Point(25, 56);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Text = "Automation Monitoring System";
            //
            // lblMenuHeader
            //
            lblMenuHeader.AutoSize = true;
            lblMenuHeader.Font = new Font("Bahnschrift", 8.5F, FontStyle.Bold);
            lblMenuHeader.ForeColor = Color.FromArgb(148, 163, 184);
            lblMenuHeader.Location = new Point(25, 104);
            lblMenuHeader.Name = "lblMenuHeader";
            lblMenuHeader.Text = "MENU";
            //
            // menuNav  (sol menü: dikey MenuStrip)
            //
            menuNav.AutoSize = false;
            menuNav.BackColor = Color.White;
            menuNav.Dock = DockStyle.None;
            menuNav.GripStyle = ToolStripGripStyle.Hidden;
            menuNav.Items.AddRange(new ToolStripItem[] { mnuAutomation, mnuWorkers, mnuMachines, mnuPermissions });
            menuNav.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            menuNav.Location = new Point(14, 128);
            menuNav.Name = "menuNav";
            menuNav.Padding = new Padding(0);
            menuNav.Size = new Size(202, 200);
            menuNav.TabIndex = 0;
            //
            // mnuAutomation
            //
            mnuAutomation.AutoSize = false;
            mnuAutomation.Font = new Font("Bahnschrift", 10.5F);
            mnuAutomation.ForeColor = Color.FromArgb(71, 85, 105);
            mnuAutomation.ImageAlign = ContentAlignment.MiddleLeft;
            mnuAutomation.ImageScaling = ToolStripItemImageScaling.None;
            mnuAutomation.Margin = new Padding(0, 0, 0, 4);
            mnuAutomation.Name = "mnuAutomation";
            mnuAutomation.Padding = new Padding(10, 0, 0, 0);
            mnuAutomation.Size = new Size(202, 44);
            mnuAutomation.Text = "Automations";
            mnuAutomation.TextAlign = ContentAlignment.MiddleLeft;
            mnuAutomation.Click += mnuAutomation_Click;
            //
            // mnuWorkers
            //
            mnuWorkers.AutoSize = false;
            mnuWorkers.Font = new Font("Bahnschrift", 10.5F);
            mnuWorkers.ForeColor = Color.FromArgb(71, 85, 105);
            mnuWorkers.ImageAlign = ContentAlignment.MiddleLeft;
            mnuWorkers.ImageScaling = ToolStripItemImageScaling.None;
            mnuWorkers.Margin = new Padding(0, 0, 0, 4);
            mnuWorkers.Name = "mnuWorkers";
            mnuWorkers.Padding = new Padding(10, 0, 0, 0);
            mnuWorkers.Size = new Size(202, 44);
            mnuWorkers.Text = "Manage Workers";
            mnuWorkers.TextAlign = ContentAlignment.MiddleLeft;
            mnuWorkers.Click += mnuWorkers_Click;
            //
            // mnuMachines
            //
            mnuMachines.AutoSize = false;
            mnuMachines.Font = new Font("Bahnschrift", 10.5F);
            mnuMachines.ForeColor = Color.FromArgb(71, 85, 105);
            mnuMachines.ImageAlign = ContentAlignment.MiddleLeft;
            mnuMachines.ImageScaling = ToolStripItemImageScaling.None;
            mnuMachines.Margin = new Padding(0, 0, 0, 4);
            mnuMachines.Name = "mnuMachines";
            mnuMachines.Padding = new Padding(10, 0, 0, 0);
            mnuMachines.Size = new Size(202, 44);
            mnuMachines.Text = "Manage Machines";
            mnuMachines.TextAlign = ContentAlignment.MiddleLeft;
            mnuMachines.Click += mnuMachines_Click;
            //
            // mnuPermissions
            //
            mnuPermissions.AutoSize = false;
            mnuPermissions.Font = new Font("Bahnschrift", 10.5F);
            mnuPermissions.ForeColor = Color.FromArgb(71, 85, 105);
            mnuPermissions.ImageAlign = ContentAlignment.MiddleLeft;
            mnuPermissions.ImageScaling = ToolStripItemImageScaling.None;
            mnuPermissions.Margin = new Padding(0, 0, 0, 4);
            mnuPermissions.Name = "mnuPermissions";
            mnuPermissions.Padding = new Padding(10, 0, 0, 0);
            mnuPermissions.Size = new Size(202, 44);
            mnuPermissions.Text = "Permissions";
            mnuPermissions.TextAlign = ContentAlignment.MiddleLeft;
            mnuPermissions.Click += mnuPermissions_Click;
            //
            // pnlTopbar  (üst bar: sayfa başlığı, saat, profil kutusu)
            //
            pnlTopbar.BackColor = Color.White;
            pnlTopbar.Controls.Add(lblPageTitle);
            pnlTopbar.Controls.Add(lblPageSub);
            pnlTopbar.Controls.Add(lblClock);
            pnlTopbar.Controls.Add(lblDate);
            pnlTopbar.Controls.Add(pnlProfileCard);
            pnlTopbar.Dock = DockStyle.Top;
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(1050, 72);
            pnlTopbar.TabIndex = 1;
            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Bahnschrift", 16F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(26, 12);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Automations";
            //
            // lblPageSub
            //
            lblPageSub.AutoSize = true;
            lblPageSub.Font = new Font("Bahnschrift", 9.5F);
            lblPageSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSub.Location = new Point(28, 42);
            lblPageSub.Name = "lblPageSub";
            lblPageSub.Text = "Subtitle";
            //
            // lblClock
            //
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.Font = new Font("Bahnschrift", 16F, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(15, 23, 42);
            lblClock.Location = new Point(636, 10);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(140, 30);
            lblClock.Text = "00:00";
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblDate
            //
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDate.Font = new Font("Bahnschrift", 9F);
            lblDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblDate.Location = new Point(616, 40);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(160, 20);
            lblDate.Text = "January 01, 2026";
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlProfileCard  (sağ üstteki profil kutusu, tıklayınca menü açılır/kapanır)
            //
            pnlProfileCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlProfileCard.BackColor = Color.White;
            pnlProfileCard.Controls.Add(picProfileSmall);
            pnlProfileCard.Controls.Add(lblCardName);
            pnlProfileCard.Controls.Add(lblCardRole);
            pnlProfileCard.Controls.Add(lblChevron);
            pnlProfileCard.Cursor = Cursors.Hand;
            pnlProfileCard.Location = new Point(796, 10);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(230, 52);
            pnlProfileCard.TabIndex = 0;
            //
            // picProfileSmall
            //
            picProfileSmall.Location = new Point(9, 8);
            picProfileSmall.Name = "picProfileSmall";
            picProfileSmall.Size = new Size(36, 36);
            picProfileSmall.SizeMode = PictureBoxSizeMode.Zoom;
            picProfileSmall.TabStop = false;
            //
            // lblCardName
            //
            lblCardName.AutoEllipsis = true;
            lblCardName.Font = new Font("Bahnschrift", 10F, FontStyle.Bold);
            lblCardName.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardName.Location = new Point(53, 8);
            lblCardName.Name = "lblCardName";
            lblCardName.Size = new Size(140, 20);
            lblCardName.Text = "Full Name";
            //
            // lblCardRole
            //
            lblCardRole.Font = new Font("Bahnschrift", 8.5F);
            lblCardRole.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardRole.Location = new Point(53, 28);
            lblCardRole.Name = "lblCardRole";
            lblCardRole.Size = new Size(140, 16);
            lblCardRole.Text = "Role";
            //
            // lblChevron
            //
            lblChevron.Font = new Font("Bahnschrift", 11F);
            lblChevron.ForeColor = Color.FromArgb(100, 116, 139);
            lblChevron.Location = new Point(198, 14);
            lblChevron.Name = "lblChevron";
            lblChevron.Size = new Size(24, 24);
            lblChevron.Text = "▾";
            lblChevron.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlProfileMenu  (açılır profil kutusu, başta gizli)
            //
            pnlProfileMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlProfileMenu.BackColor = Color.White;
            pnlProfileMenu.Controls.Add(picProfileLarge);
            pnlProfileMenu.Controls.Add(lblMenuName);
            pnlProfileMenu.Controls.Add(lblMenuUsername);
            pnlProfileMenu.Controls.Add(lblMenuRole);
            pnlProfileMenu.Controls.Add(btnChangePhoto);
            pnlProfileMenu.Controls.Add(btnLogout);
            pnlProfileMenu.Location = new Point(976, 66);
            pnlProfileMenu.Name = "pnlProfileMenu";
            pnlProfileMenu.Size = new Size(280, 272);
            pnlProfileMenu.TabIndex = 3;
            pnlProfileMenu.Visible = false;
            //
            // picProfileLarge
            //
            picProfileLarge.Cursor = Cursors.Hand;
            picProfileLarge.Location = new Point(104, 18);
            picProfileLarge.Name = "picProfileLarge";
            picProfileLarge.Size = new Size(72, 72);
            picProfileLarge.SizeMode = PictureBoxSizeMode.Zoom;
            picProfileLarge.TabStop = false;
            picProfileLarge.Click += btnChangePhoto_Click;
            //
            // lblMenuName
            //
            lblMenuName.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
            lblMenuName.ForeColor = Color.FromArgb(15, 23, 42);
            lblMenuName.Location = new Point(0, 98);
            lblMenuName.Name = "lblMenuName";
            lblMenuName.Size = new Size(280, 24);
            lblMenuName.Text = "Full Name";
            lblMenuName.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblMenuUsername
            //
            lblMenuUsername.Font = new Font("Bahnschrift", 9.5F);
            lblMenuUsername.ForeColor = Color.FromArgb(100, 116, 139);
            lblMenuUsername.Location = new Point(0, 122);
            lblMenuUsername.Name = "lblMenuUsername";
            lblMenuUsername.Size = new Size(280, 20);
            lblMenuUsername.Text = "@username";
            lblMenuUsername.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblMenuRole
            //
            lblMenuRole.BackColor = Color.FromArgb(235, 242, 255);
            lblMenuRole.Font = new Font("Bahnschrift", 8.5F, FontStyle.Bold);
            lblMenuRole.ForeColor = Color.FromArgb(37, 99, 235);
            lblMenuRole.Location = new Point(95, 148);
            lblMenuRole.Name = "lblMenuRole";
            lblMenuRole.Size = new Size(90, 22);
            lblMenuRole.Text = "ROLE";
            lblMenuRole.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnChangePhoto
            //
            btnChangePhoto.Location = new Point(16, 184);
            btnChangePhoto.Name = "btnChangePhoto";
            btnChangePhoto.Size = new Size(248, 34);
            btnChangePhoto.TabIndex = 0;
            btnChangePhoto.Text = "Change Photo";
            btnChangePhoto.Click += btnChangePhoto_Click;
            //
            // btnLogout
            //
            btnLogout.Location = new Point(16, 224);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(248, 34);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Log Out";
            btnLogout.Click += btnLogout_Click;
            //
            // pnlContent  (seçilen menünün sayfası buraya yüklenir)
            //
            pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(26);
            pnlContent.TabIndex = 2;
            pnlContent.Click += pnlContent_Click;
            //
            // clockTimer
            //
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlProfileMenu);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopbar);
            Controls.Add(pnlSidebar);
            Font = new Font("Bahnschrift", 9.5F);
            MainMenuStrip = menuNav;
            MinimumSize = new Size(1100, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AlüTesis - Automation Monitoring";
            menuNav.ResumeLayout(false);
            menuNav.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlTopbar.ResumeLayout(false);
            pnlTopbar.PerformLayout();
            pnlProfileCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProfileSmall).EndInit();
            pnlProfileMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProfileLarge).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblLogoSub;
        private Label lblMenuHeader;
        private MenuStrip menuNav;
        private ToolStripMenuItem mnuAutomation;
        private ToolStripMenuItem mnuWorkers;
        private ToolStripMenuItem mnuMachines;
        private ToolStripMenuItem mnuPermissions;
        private Panel pnlTopbar;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Label lblClock;
        private Label lblDate;
        private Panel pnlProfileCard;
        private PictureBox picProfileSmall;
        private Label lblCardName;
        private Label lblCardRole;
        private Label lblChevron;
        private Panel pnlProfileMenu;
        private PictureBox picProfileLarge;
        private Label lblMenuName;
        private Label lblMenuUsername;
        private Label lblMenuRole;
        private Button btnChangePhoto;
        private Button btnLogout;
        private Panel pnlContent;
        private System.Windows.Forms.Timer clockTimer;
    }
}

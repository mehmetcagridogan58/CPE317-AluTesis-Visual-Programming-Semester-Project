using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;
using AluminyumTesisi.Pages;

namespace AluminyumTesisi.Forms
{
    // Login sonrası açılan ana ekran:
    //   solda dikey menü, üstte başlık + saat + profil kutusu,
    //   profil kutusuna tıklayınca açılıp kapanan profil menüsü,
    //   ortada seçilen menünün sayfası (UserControl).
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private ToolStripMenuItem _activeNav;
        private readonly NavMenuRenderer _navRenderer = new NavMenuRenderer();

        // Menü butonlarının ikonları (Windows'un "Segoe MDL2 Assets" ikon fontundan)
        private readonly Dictionary<ToolStripMenuItem, char> _navIcons;

        // Login tarafı "çıkış mı yapıldı, yoksa pencere mi kapatıldı" ayırt etsin diye.
        public bool LoggedOut { get; private set; }

        public MainForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));

            _navIcons = new Dictionary<ToolStripMenuItem, char>
            {
                { mnuAutomation, '\uE9D9' }, // grafik/teşhis
                { mnuWorkers,    '\uE716' }, // kişiler
                { mnuMachines,   '\uE90F' }, // anahtar (makine)
                { mnuPermissions, '\uE72E' }  // kilit (yetki)
            };

            ApplyTheme();
            LoadProfile();
            ApplyRolePermissions();

            clockTimer.Start();
            clockTimer_Tick(this, EventArgs.Empty);

            mnuAutomation_Click(this, EventArgs.Empty);
        }

        // ---------- Görünüm ----------

        private void ApplyTheme()
        {
            Theme.AddBorder(pnlSidebar, top: false, bottom: false, left: false); // sağ çizgi
            Theme.AddBorder(pnlTopbar, top: false, right: false, left: false);   // alt çizgi
            Theme.AddBorder(pnlProfileCard);
            Theme.AddBorder(pnlProfileMenu);

            Theme.StylePrimaryButton(btnChangePhoto);
            Theme.StyleDangerButton(btnLogout);

            // Sol menü (MenuStrip) kendi renderer sınıfımızla çiziliyor
            menuNav.Renderer = _navRenderer;
            foreach (var nav in _navIcons.Keys)
                SetNavStyle(nav, false);

            // Profil kutusunun içindeki her şeye tıklanınca da menü açılsın/kapansın.
            pnlProfileCard.Click += pnlProfileCard_Click;
            foreach (Control c in pnlProfileCard.Controls)
            {
                c.Click += pnlProfileCard_Click;
                c.Cursor = Cursors.Hand;
            }
            pnlTopbar.Click += (s, e) => SetProfileMenu(false);
        }

        private void SetNavStyle(ToolStripMenuItem nav, bool active)
        {
            if (active) _navRenderer.ActiveItem = nav;
            nav.Font = Theme.GetFont(10.5F, active ? FontStyle.Bold : FontStyle.Regular);
            Color iconColor = active ? Theme.Primary : Color.FromArgb(71, 85, 105);

            nav.Image?.Dispose();
            try
            {
                nav.Image = CreateIcon(_navIcons[nav], iconColor);
            }
            catch
            {
                nav.Image = null;   // ikon fontu yoksa menü ikonsuz görünür
            }
            menuNav.Invalidate();
        }

        private static Image CreateIcon(char glyph, Color color)
        {
            var bmp = new Bitmap(28, 20);
            using (var g = Graphics.FromImage(bmp))
            using (var font = new Font("Segoe MDL2 Assets", 12F))
            using (var brush = new SolidBrush(color))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString(glyph.ToString(), font, brush, 0, 1);
            }
            return bmp;
        }

        // ---------- Profil ----------

        private void LoadProfile()
        {
            lblCardName.Text = _currentUser.FullName;
            lblCardRole.Text = _currentUser.RoleDisplay;
            lblMenuName.Text = _currentUser.FullName;
            lblMenuUsername.Text = "@" + _currentUser.Username;
            lblMenuRole.Text = _currentUser.RoleDisplay.ToUpper();

            try
            {
                picProfileSmall.Image?.Dispose();
                picProfileLarge.Image?.Dispose();
                picProfileSmall.Image = ProfilePhotoHelper.LoadPhoto(_currentUser.Username, _currentUser.FullName, picProfileSmall.Width);
                picProfileLarge.Image = ProfilePhotoHelper.LoadPhoto(_currentUser.Username, _currentUser.FullName, picProfileLarge.Width);
                Theme.MakeCircle(picProfileSmall);
                Theme.MakeCircle(picProfileLarge);
            }
            catch (Exception ex)
            {
                // Fotoğraf bozuksa/okunamıyorsa program açılmaya devam etsin, sadece fotoğraf boş kalsın.
                picProfileSmall.Image = null;
                picProfileLarge.Image = null;
                MessageBox.Show("Could not load profile photo:\n" + ex.Message, "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Profil kutusu: tıklayınca aç, tekrar tıklayınca kapat (toggle).
        private void pnlProfileCard_Click(object sender, EventArgs e)
        {
            SetProfileMenu(!pnlProfileMenu.Visible);
        }

        private void SetProfileMenu(bool open)
        {
            pnlProfileMenu.Visible = open;
            if (open) pnlProfileMenu.BringToFront();
            lblChevron.Text = open ? "▴" : "▾";
            pnlProfileCard.BackColor = open ? Theme.Hover : Theme.Surface;
        }

        private void pnlContent_Click(object sender, EventArgs e) => SetProfileMenu(false);

        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Select profile photo";
                dlg.Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    ProfilePhotoHelper.SavePhoto(_currentUser.Username, dlg.FileName);
                    LoadProfile();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not load photo:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show("Are you sure you want to log out?", "Log Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            LoggedOut = true;
            Close();
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
        }

        // ---------- Yetki ----------

        // İşçi, makine ve yetkilendirme menülerini sadece Admin görür.
        private void ApplyRolePermissions()
        {
            mnuWorkers.Visible = _currentUser.IsAdmin;
            mnuMachines.Visible = _currentUser.IsAdmin;
            mnuPermissions.Visible = _currentUser.IsAdmin;
        }

        // ---------- Menü ----------

        private void mnuAutomation_Click(object sender, EventArgs e)
        {
            OpenPage(mnuAutomation, () => new AutomationPage(_currentUser),
                "Automations", "Live status of the machines in the plant");
        }

        private void mnuWorkers_Click(object sender, EventArgs e)
        {
            OpenPage(mnuWorkers, () => new WorkersPage(_currentUser.Id),
                "Manage Workers", "Manage the users who can log in to the system");
        }

        private void mnuMachines_Click(object sender, EventArgs e)
        {
            OpenPage(mnuMachines, () => new MachinesPage(_currentUser),
                "Manage Machines", "Manage the machines in the plant");
        }

        private void mnuPermissions_Click(object sender, EventArgs e)
        {
            OpenPage(mnuPermissions, () => new PermissionsPage(),
                "Permissions", "Choose which machines each worker can access and view charts for");
        }

        private void OpenPage(ToolStripMenuItem nav, Func<UserControl> createPage, string title, string subtitle)
        {
            SetProfileMenu(false);

            UserControl page;
            try
            {
                page = createPage();
            }
            catch (Exception ex)
            {
                // Sayfa açılamazsa mevcut sayfa ekranda kalır.
                MessageBox.Show("Could not open page:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (Control old in pnlContent.Controls.Cast<Control>().ToList())
            {
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;

            if (_activeNav != null) SetNavStyle(_activeNav, false);
            _activeNav = nav;
            SetNavStyle(_activeNav, true);
        }
    }
}

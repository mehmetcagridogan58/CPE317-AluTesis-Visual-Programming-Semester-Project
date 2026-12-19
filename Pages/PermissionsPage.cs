using System.ComponentModel;
using AluminyumTesisi.Data;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;

namespace AluminyumTesisi.Pages
{
    // "Yetkilendirme" sayfası (sadece Admin görür).
    // Solda işçi seçilir, sağda her makine için:
    //   Erişim  -> işçi makineyi Otomasyonlar sayfasında görür ve çalıştırıp durdurabilir
    //   Grafik  -> işçi makinenin grafiğini açabilir (Erişim olmadan verilemez)
    public partial class PermissionsPage : UserControl
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly PermissionRepository _permRepo = new PermissionRepository();

        private BindingList<MachinePermission> _permissions;
        private User _selectedUser;
        private bool _isDirty;
        private bool _ignoreSelectionChange;
        private bool _ignoreCellChange;

        public PermissionsPage()
        {
            InitializeComponent();
            ApplyTheme();
            LoadUsers();
        }

        // ---------- Yükleme ----------

        private void LoadUsers()
        {
            try
            {
                var workers = _userRepo.GetAll().Where(u => !u.IsAdmin).ToList();
                lstUsers.DataSource = workers;
                lstUsers.DisplayMember = nameof(User.FullName);

                if (workers.Count == 0)
                {
                    lblUsersSub.Text = "No workers yet. Add them first on the Manage Workers page.";
                    ShowPermissionsFor(null);
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not load workers:\n" + ex.Message);
            }
        }

        private void ShowPermissionsFor(User user)
        {
            _selectedUser = user;
            bool hasUser = user != null;

            dgvPerms.Enabled = hasUser;
            btnSave.Enabled = hasUser;
            btnUndo.Enabled = hasUser;

            if (!hasUser)
            {
                lblPermTitle.Text = "Machine Permissions";
                dgvPerms.DataSource = null;
                SetDirty(false);
                return;
            }

            lblPermTitle.Text = $"{user.FullName} - Machine Permissions";

            try
            {
                _ignoreCellChange = true;
                _permissions = new BindingList<MachinePermission>(_permRepo.GetAllWithUserStatus(user.Id));
                dgvPerms.DataSource = _permissions;
            }
            catch (Exception ex)
            {
                ShowError("Could not load permissions:\n" + ex.Message);
            }
            finally
            {
                _ignoreCellChange = false;
            }
            SetDirty(false);
        }

        // Sadece Erişim ve Grafik sütunları düzenlenebilir.
        private void dgvPerms_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn col in dgvPerms.Columns)
            {
                bool editable = col.DataPropertyName == nameof(MachinePermission.HasAccess)
                             || col.DataPropertyName == nameof(MachinePermission.CanViewChart);
                col.ReadOnly = !editable;
                if (editable)
                {
                    // Fill modunda Width değiştirmek hata veriyor; bunun yerine
                    // FillWeight ile checkbox sütunlarını diğerlerinden dar yapıyoruz.
                    col.FillWeight = 40;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        // ---------- İşçi seçimi ----------

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_ignoreSelectionChange) return;
            var newUser = lstUsers.SelectedItem as User;
            if (newUser == null || newUser == _selectedUser) return;

            // Kaydedilmemiş değişiklik varsa sor
            if (_isDirty && _selectedUser != null)
            {
                var answer = MessageBox.Show(
                    $"There are unsaved changes for {_selectedUser.FullName}. Save them?",
                    "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (answer == DialogResult.Cancel)
                {
                    // Seçimi eski işçiye geri al
                    _ignoreSelectionChange = true;
                    lstUsers.SelectedItem = _selectedUser;
                    _ignoreSelectionChange = false;
                    return;
                }
                if (answer == DialogResult.Yes && !SavePermissions())
                    return;
            }

            ShowPermissionsFor(newUser);
        }

        // ---------- Checkbox kuralları ----------

        // Checkbox'a tıklanınca değer hemen işlensin (normalde hücreden çıkınca işlenir).
        private void dgvPerms_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPerms.IsCurrentCellDirty)
                dgvPerms.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvPerms_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_ignoreCellChange || e.RowIndex < 0 || _permissions == null) return;

            var p = _permissions[e.RowIndex];
            string column = dgvPerms.Columns[e.ColumnIndex].DataPropertyName;

            _ignoreCellChange = true;
            if (column == nameof(MachinePermission.CanViewChart) && p.CanViewChart)
                p.HasAccess = true;          // grafik yetkisi erişim gerektirir
            if (column == nameof(MachinePermission.HasAccess) && !p.HasAccess)
                p.CanViewChart = false;      // erişim kalkınca grafik de kalkar
            _permissions.ResetItem(e.RowIndex);
            _ignoreCellChange = false;

            SetDirty(true);
        }

        // ---------- Kaydet / Geri Al ----------

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SavePermissions())
                MessageBox.Show($"Permissions saved for {_selectedUser.FullName}.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool SavePermissions()
        {
            if (_selectedUser == null || _permissions == null) return false;

            try
            {
                var list = _permissions
                    .Where(p => p.HasAccess)
                    .Select(p => (p.MachineId, p.CanViewChart))
                    .ToList();

                _permRepo.SaveUserPermissions(_selectedUser.Id, list);   // transaction ile kaydedilir
                SetDirty(false);
                return true;
            }
            catch (Exception ex)
            {
                ShowError("Could not save permissions:\n" + ex.Message);
                return false;
            }
        }

        private void btnUndo_Click(object sender, EventArgs e) => ShowPermissionsFor(_selectedUser);

        private void SetDirty(bool dirty)
        {
            _isDirty = dirty;
            lblDirty.Visible = dirty;
        }

        // ---------- Görünüm ----------

        private void ApplyTheme()
        {
            Theme.AddBorder(pnlUsersCard);
            Theme.AddBorder(pnlPermCard);
            Theme.AddBorder(pnlPermFooter, left: false, right: false, bottom: false);
            Theme.StyleGrid(dgvPerms);
            Theme.StylePrimaryButton(btnSave);

            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.FlatAppearance.BorderColor = Theme.Border;
            btnUndo.FlatAppearance.MouseOverBackColor = Theme.Hover;
            btnUndo.BackColor = Theme.Surface;
            btnUndo.ForeColor = Theme.TextMuted;
            btnUndo.Font = Theme.GetFont(10.5F, FontStyle.Bold);
            btnUndo.Cursor = Cursors.Hand;
        }

        // İşçi listesi: ad soyad + kullanıcı adı, seçili olan mavi.
        private void lstUsers_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var user = (User)lstUsers.Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) != 0;

            using (var bg = new SolidBrush(selected ? Theme.PrimaryLight : Theme.Surface))
                e.Graphics.FillRectangle(bg, e.Bounds);

            using (var nameBrush = new SolidBrush(selected ? Theme.Primary : Theme.Text))
            using (var subBrush = new SolidBrush(Theme.TextMuted))
            using (var nameFont = Theme.GetFont(10.5F, FontStyle.Bold))
            using (var subFont = Theme.GetFont(8.5F))
            {
                e.Graphics.DrawString(user.FullName, nameFont, nameBrush, e.Bounds.X + 10, e.Bounds.Y + 8);
                string sub = "@" + user.Username + (user.IsActive ? "" : "  ·  inactive");
                e.Graphics.DrawString(sub, subFont, subBrush, e.Bounds.X + 10, e.Bounds.Y + 29);
            }
        }

        private static void ShowError(string msg) =>
            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

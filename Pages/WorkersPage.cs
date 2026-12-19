using AluminyumTesisi.Data;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;

namespace AluminyumTesisi.Pages
{
    // "İşçi Ekle / Sil" sayfası (sadece Admin görür).
    // Listeden bir kullanıcıya tıklanınca form "düzenleme" moduna geçer.
    public partial class WorkersPage : UserControl
    {
        private readonly UserRepository _repo = new UserRepository();
        private readonly int _currentUserId;

        // Düzenlenen kullanıcı (null ise form "yeni kullanıcı" modunda)
        private User _editingUser;

        public WorkersPage(int currentUserId)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUserId = currentUserId;
            cmbRole.SelectedIndex = 0; // Worker
            LoadUsers();
            SetEditMode(null);
        }

        private void LoadUsers()
        {
            try
            {
                dgvWorkers.DataSource = _repo.GetAll();
                dgvWorkers.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError("Could not load users:\n" + ex.Message);
            }
        }

        // ---------- Form modu ----------

        private void SetEditMode(User user)
        {
            _editingUser = user;
            bool editing = user != null;

            lblFormTitle.Text = editing ? "Edit User" : "New User";
            lblFormSub.Text = editing ? $"Editing user #{user.Id}" : "Create a manager or worker account";
            lblPassword.Text = editing ? "New password (leave empty to keep)" : "Password (at least 6 characters)";

            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            StyleModeButtons();

            if (editing)
            {
                txtUsername.Text = user.Username;
                txtFullName.Text = user.FullName;
                cmbRole.SelectedItem = user.Role;
                chkActive.Checked = user.IsActive;
            }
            else
            {
                txtUsername.Clear();
                txtFullName.Clear();
                cmbRole.SelectedIndex = 0;
                chkActive.Checked = true;
                dgvWorkers.ClearSelection();
            }
            txtPassword.Clear();
        }

        private void dgvWorkers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvWorkers.Rows[e.RowIndex].DataBoundItem is User user)
                SetEditMode(user);
        }

        private void btnClear_Click(object sender, EventArgs e) => SetEditMode(null);

        // ---------- Doğrulama ----------

        // Hata varsa mesajı döner, yoksa null.
        private string ValidateForm(bool passwordRequired)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length < 3 || username.Contains(' '))
            {
                txtUsername.Focus();
                return "Username must be at least 3 characters with no spaces.";
            }
            if (txtFullName.Text.Trim().Length == 0)
            {
                txtFullName.Focus();
                return "Full name cannot be empty.";
            }
            if ((passwordRequired || txtPassword.Text.Length > 0) && txtPassword.Text.Length < 6)
            {
                txtPassword.Focus();
                return "Password must be at least 6 characters.";
            }
            return null;
        }

        // ---------- Ekle ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string error = ValidateForm(passwordRequired: true);
            if (error != null) { ShowWarning(error); return; }

            try
            {
                string username = txtUsername.Text.Trim();
                if (_repo.UsernameExists(username))
                {
                    ShowWarning("This username already exists.");
                    return;
                }

                _repo.Add(new User
                {
                    Username = username,
                    FullName = txtFullName.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    IsActive = chkActive.Checked
                }, txtPassword.Text);

                LoadUsers();
                SetEditMode(null);
                MessageBox.Show("User added.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not add user:\n" + ex.Message);
            }
        }

        // ---------- Güncelle ----------

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_editingUser == null) return;

            string error = ValidateForm(passwordRequired: false);
            if (error != null) { ShowWarning(error); return; }

            string newRole = cmbRole.SelectedItem.ToString();

            // Admin kendini işçiye düşüremez ya da pasif yapamaz (sisteme kilitlenmesin).
            if (_editingUser.Id == _currentUserId && (newRole != "Admin" || !chkActive.Checked))
            {
                ShowWarning("You cannot change your own role or deactivate your own account.");
                return;
            }

            try
            {
                string username = txtUsername.Text.Trim();
                if (_repo.UsernameExists(username, _editingUser.Id))
                {
                    ShowWarning("This username is used by another user.");
                    return;
                }

                _repo.Update(new User
                {
                    Id = _editingUser.Id,
                    Username = username,
                    FullName = txtFullName.Text.Trim(),
                    Role = newRole,
                    IsActive = chkActive.Checked
                });

                if (txtPassword.Text.Length > 0)
                    _repo.UpdatePassword(_editingUser.Id, txtPassword.Text);

                LoadUsers();
                SetEditMode(null);
                MessageBox.Show("User updated.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not update user:\n" + ex.Message);
            }
        }

        // ---------- Sil ----------

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWorkers.CurrentRow?.DataBoundItem is not User selected || dgvWorkers.SelectedRows.Count == 0)
            {
                ShowWarning("Please select a user from the list.");
                return;
            }
            if (selected.Id == _currentUserId)
            {
                ShowWarning("You cannot delete your own account.");
                return;
            }

            var answer = MessageBox.Show(
                $"Delete {selected.FullName} ({selected.Username})?\nTheir machine permissions will also be deleted.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                _repo.Delete(selected.Id);
                LoadUsers();
                SetEditMode(null);
            }
            catch (Exception ex)
            {
                ShowError("Could not delete user:\n" + ex.Message);
            }
        }

        // ---------- Görünüm ----------

        private void ApplyTheme()
        {
            Theme.AddBorder(pnlGridCard);
            Theme.AddBorder(pnlFormCard);
            Theme.StyleGrid(dgvWorkers);
            Theme.StyleDangerButton(btnDelete);

            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseOverBackColor = Theme.Hover;
            btnClear.BackColor = Theme.Surface;
            btnClear.ForeColor = Theme.TextMuted;
            btnClear.Font = Theme.GetFont(9.5F);
            btnClear.Cursor = Cursors.Hand;
        }

        // Aktif mod butonu mavi dolu, pasif olan gri görünür.
        private void StyleModeButtons()
        {
            foreach (var b in new[] { btnAdd, btnUpdate })
            {
                Theme.StylePrimaryButton(b);
                if (!b.Enabled)
                {
                    b.BackColor = Theme.Hover;
                    b.ForeColor = Theme.TextMuted;
                }
            }
        }

        private static void ShowWarning(string msg) =>
            MessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void ShowError(string msg) =>
            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

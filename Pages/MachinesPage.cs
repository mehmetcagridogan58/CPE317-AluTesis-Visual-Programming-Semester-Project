using AluminyumTesisi.Data;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;

namespace AluminyumTesisi.Pages
{
    // "Makine Ekle / Sil" sayfası.
    // Ekleme, düzenleme (güncelleme) ve silme sadece Admin (yönetici) içindir.
    // Listeden bir makineye tıklanınca form "düzenleme" moduna geçer.
    public partial class MachinesPage : UserControl
    {
        private static readonly Font BoldCellFont = Theme.GetFont(10F, FontStyle.Bold);
        private readonly MachineRepository _repo = new MachineRepository();
        private readonly User _currentUser;

        // Düzenlenen makine (null ise form "yeni makine" modunda)
        private Machine _editingMachine;

        public MachinesPage(User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;
            dgvMachines.CellFormatting += dgvMachines_CellFormatting;
            LoadMachines();
            SetEditMode(null);

            // Ek güvenlik: sayfa bir şekilde işçiye açılırsa hiçbir değişiklik yapamasın.
            if (!_currentUser.IsAdmin)
            {
                pnlFormCard.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void LoadMachines()
        {
            try
            {
                dgvMachines.DataSource = _repo.GetAll();
                dgvMachines.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError("Could not load machines:\n" + ex.Message);
            }
        }

        // Durum sütununu renklendir: Running yeşil, Fault kırmızı, Maintenance turuncu.
        private void dgvMachines_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMachines.Columns[e.ColumnIndex].DataPropertyName != nameof(Machine.Status) || e.Value == null)
                return;

            e.CellStyle.ForeColor = e.Value.ToString() switch
            {
                "Running" => Theme.Success,
                "Fault" => Theme.Danger,
                "Maintenance" => Theme.Warning,
                _ => Theme.TextMuted
            };
            e.CellStyle.Font = BoldCellFont;
        }

        // ---------- Form modu ----------

        private void SetEditMode(Machine machine)
        {
            _editingMachine = machine;
            bool editing = machine != null;

            lblFormTitle.Text = editing ? "Edit Machine" : "New Machine";
            // Durum (Çalışıyor/Durdu/Bakım/Arıza) bu formdan değiştirilmez; o işletme bilgisidir ve
            // Otomasyonlar sayfasındaki Başlat/Durdur butonlarıyla ve otomatik durdurmayla değişir.
            lblFormSub.Text = editing ? $"Editing {machine.Code}" : "Machine is added as \"Stopped\"";

            btnAdd.Enabled = !editing;
            btnUpdate.Enabled = editing;
            StyleModeButtons();

            if (editing)
            {
                txtCode.Text = machine.Code;
                txtName.Text = machine.Name;
                cmbType.Text = machine.MachineType;
                numMaxTemp.Value = Math.Clamp((decimal)machine.MaxTemp, numMaxTemp.Minimum, numMaxTemp.Maximum);
            }
            else
            {
                txtCode.Clear();
                txtName.Clear();
                cmbType.SelectedIndex = 0;
                numMaxTemp.Value = 100;
                dgvMachines.ClearSelection();
            }
        }

        private void dgvMachines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_currentUser.IsAdmin || e.RowIndex < 0) return;
            if (dgvMachines.Rows[e.RowIndex].DataBoundItem is Machine machine)
                SetEditMode(machine);
        }

        private void btnClear_Click(object sender, EventArgs e) => SetEditMode(null);

        // ---------- Doğrulama ----------

        // Formdaki bilgilerle bir Machine nesnesi oluşturur; hata varsa mesajı döner.
        private string ReadForm(out Machine machine)
        {
            machine = null;
            string code = txtCode.Text.Trim().ToUpper();
            string name = txtName.Text.Trim();
            string type = cmbType.Text.Trim();

            if (code.Length == 0 || code.Contains(' '))
            {
                txtCode.Focus();
                return "Machine code cannot be empty or contain spaces.";
            }
            if (name.Length == 0)
            {
                txtName.Focus();
                return "Machine name cannot be empty.";
            }
            if (type.Length == 0)
            {
                cmbType.Focus();
                return "Select or type a machine type.";
            }

            machine = new Machine
            {
                Code = code,
                Name = name,
                MachineType = type,
                MaxTemp = (double)numMaxTemp.Value,
                Status = "Stopped"   // yeni makine durdurulmuş olarak eklenir
            };
            return null;
        }

        // ---------- Ekle ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin) return;

            string error = ReadForm(out Machine machine);
            if (error != null) { ShowWarning(error); return; }

            try
            {
                if (_repo.CodeExists(machine.Code))
                {
                    ShowWarning("This machine code already exists.");
                    return;
                }

                _repo.Add(machine);
                LoadMachines();
                SetEditMode(null);
                MessageBox.Show("Machine added.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not add machine:\n" + ex.Message);
            }
        }

        // ---------- Güncelle (sadece Admin) ----------

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin)
            {
                ShowWarning("Only a manager can update machine details.");
                return;
            }
            if (_editingMachine == null) return;

            string error = ReadForm(out Machine machine);
            if (error != null) { ShowWarning(error); return; }
            machine.Id = _editingMachine.Id;
            machine.Status = _editingMachine.Status;   // güncellemede durum korunur

            try
            {
                // Kod başka bir makinede kullanılıyor mu? (kendisi hariç)
                if (_repo.CodeExists(machine.Code, machine.Id))
                {
                    ShowWarning("This machine code is used by another machine.");
                    return;
                }

                _repo.Update(machine);
                LoadMachines();
                SetEditMode(null);
                MessageBox.Show("Machine updated.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not update machine:\n" + ex.Message);
            }
        }

        // ---------- Sil ----------

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin) return;

            if (dgvMachines.CurrentRow?.DataBoundItem is not Machine selected || dgvMachines.SelectedRows.Count == 0)
            {
                ShowWarning("Please select a machine from the list.");
                return;
            }

            var answer = MessageBox.Show(
                $"Delete {selected.Code} - {selected.Name}?\nAll of its log records and permissions will also be deleted.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            try
            {
                _repo.Delete(selected.Id);
                LoadMachines();
                SetEditMode(null);
            }
            catch (Exception ex)
            {
                ShowError("Could not delete machine:\n" + ex.Message);
            }
        }

        // ---------- Görünüm ----------

        private void ApplyTheme()
        {
            Theme.AddBorder(pnlGridCard);
            Theme.AddBorder(pnlFormCard);
            Theme.StyleGrid(dgvMachines);
            Theme.StyleDangerButton(btnDelete);

            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseOverBackColor = Theme.Hover;
            btnClear.BackColor = Theme.Surface;
            btnClear.ForeColor = Theme.TextMuted;
            btnClear.Font = Theme.GetFont(9.5F);
            btnClear.Cursor = Cursors.Hand;
        }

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

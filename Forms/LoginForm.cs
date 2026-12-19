using System;
using System.Windows.Forms;
using AluminyumTesisi.Data;
using AluminyumTesisi.Helpers;
using AluminyumTesisi.Models;

namespace AluminyumTesisi.Forms
{
    public partial class LoginForm : Form
    {
        int remainingAttempts = 3;

        private readonly UserRepository _userRepo = new UserRepository();

        // Giriş başarılı olunca dolu olur; Program.cs bunu MainForm'a verir.
        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            // Ana ekranla aynı tema
            Theme.AddBorder(pnlCard);
            Theme.StylePrimaryButton(btnLogin);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Theme.Border;
            btnExit.FlatAppearance.MouseOverBackColor = Theme.Hover;
            btnExit.BackColor = Theme.Surface;
            btnExit.ForeColor = Theme.TextMuted;
            btnExit.Font = Theme.GetFont(10.5F, FontStyle.Bold);
            btnExit.Cursor = Cursors.Hand;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            lblInfo.Text = "";

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            bool hasError = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                errorProvider1.SetError(txtUsername, "Username cannot be empty.");
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(txtPassword, "Password cannot be empty.");
                hasError = true;
            }

            if (hasError)
            {
                return;
            }

            // Kullanıcı adı ve şifre veritabanından kontrol edilir
            // (şifre hash + salt ile doğrulanır, pasif kullanıcılar giriş yapamaz).
            User user;
            try
            {
                user = _userRepo.Authenticate(username, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error, login could not be checked:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (user != null)
            {
                LoggedInUser = user;
                DialogResult = DialogResult.OK;   // formu kapatır, Program.cs ana ekranı açar
                Close();
            }
            else
            {
                remainingAttempts--;

                if (remainingAttempts > 0)
                {
                    lblInfo.Text = "Login failed! Attempts left: " + remainingAttempts;
                    MessageBox.Show(
                        "Wrong username or password!",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
                else
                {
                    lblInfo.Text = "3 failed attempts. Login locked.";
                    btnLogin.Enabled = false;
                    txtUsername.Enabled = false;
                    txtPassword.Enabled = false;
                    MessageBox.Show(
                        "Too many failed attempts. Login locked!",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the program?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DialogResult = DialogResult.Cancel;   // Program.cs uygulamayı kapatır
                Close();
            }
        }
    }
}

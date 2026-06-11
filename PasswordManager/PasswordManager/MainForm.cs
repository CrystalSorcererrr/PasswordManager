using PasswordManager.Models;
using PasswordManager.Services;

namespace PasswordManager
{
    public partial class MainForm : Form
    {
        private PasswordService service;
        public MainForm()
        {
            InitializeComponent();

            service = new PasswordService();

            RefreshGrid();
        }
        private void RefreshGrid()
        {
            dgvPasswords.DataSource = null;
            dgvPasswords.DataSource = service.Passwords;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSite.Text == "" ||
     txtLogin.Text == "" ||
     txtPassword.Text == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            PasswordEntry entry = new PasswordEntry
            {
                Site = txtSite.Text,
                Login = txtLogin.Text,
                Password = txtPassword.Text
            };

            service.AddPassword(entry);

            RefreshGrid();

            txtSite.Clear();
            txtLogin.Clear();
            txtPassword.Clear();
        }
        private void btnDelete_Click(
    object sender,
    EventArgs e)
        {
            if (dgvPasswords.CurrentRow == null)
                return;

            int index =
                dgvPasswords.CurrentRow.Index;

            service.RemovePassword(index);

            RefreshGrid();
        }
        private void btnSearch_Click( object sender, EventArgs e)
        {
            if (txtSite.Text == "")
            {
                MessageBox.Show(
                    "Введите сайт для поиска");

                return;
            }

            var result =
                service.FindPassword(txtSite.Text);

            if (result == null)
            {
                MessageBox.Show(
                    "Запись не найдена");

                return;
            }

            MessageBox.Show(
                $"Сайт: {result.Site}\n" +
                $"Логин: {result.Login}\n" +
                $"Пароль: {result.Password}");
        }
        private string GeneratePassword(int length)
        {
            const string chars =
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
                "abcdefghijklmnopqrstuvwxyz" +
                "0123456789" +
                "!@#$%^&*";

            Random random = new Random();

            char[] password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] =
                    chars[random.Next(chars.Length)];
            }

            return new string(password);
        }
        private void btnGenerate_Click(
    object sender,
    EventArgs e)
        {
            txtPassword.Text =
                GeneratePassword(16);
        }

    }

}

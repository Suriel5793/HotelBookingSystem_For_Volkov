using System;
using System.Windows.Forms;
using Diplom.Services;
using Diplom.Models;

namespace Diplom.Forms
{
    public partial class LoginForm : Form
    {
        private DatabaseService _db;

        public LoginForm()
        {
            InitializeComponent();
            _db = new DatabaseService();
            this.AcceptButton = btnLogin;
            this.CancelButton = btnExit;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (!ValidationHelper.IsValidString(login) || !ValidationHelper.IsValidString(password))
            {
                MessageBox.Show("Введите логин и пароль", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _db.AuthenticateUser(login, password);

            if (user != null)
            {
                DataStore.CurrentUser = user;
                Logger.Log($"Успешный вход в систему. Пользователь: {user.Login} (Роль: {user.Role})");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                Logger.Log($"Неудачная попытка входа. Логин: {login}");
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
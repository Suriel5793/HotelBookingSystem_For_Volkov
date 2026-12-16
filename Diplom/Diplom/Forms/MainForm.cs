using System;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class MainForm : Form
    {
        private ToolTip _toolTip;
        public MainForm()
        {
            InitializeComponent();
            _toolTip = new ToolTip();
            _toolTip.SetToolTip(menuStrip1, "Главное меню системы управления отелем");
        }

        private void расчётПоказателейToolStripMenuItem_Click(object sender, EventArgs e) => new ModelInputForm().ShowDialog();
        private void управлениеНомерамиToolStripMenuItem_Click(object sender, EventArgs e) => new RoomsForm().ShowDialog();
        private void управлениеБронированиямиToolStripMenuItem_Click(object sender, EventArgs e) => new BookingsForm().ShowDialog();
        private void графикиToolStripMenuItem_Click(object sender, EventArgs e) => new ChartsForm().ShowDialog();
        private void рекомендацииToolStripMenuItem_Click(object sender, EventArgs e) => new ForecastForm().ShowDialog();
        private void управлениеФакторамиToolStripMenuItem_Click(object sender, EventArgs e) => new ExternalFactorsForm().ShowDialog();
        private void управлениеПользователямиToolStripMenuItem_Click(object sender, EventArgs e) => new UsersForm().ShowDialog();

        private void выходИзПрограммыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (DataStore.CurrentUser != null)
            {
                if (DataStore.CurrentUser.Role == "manager")
                {
                    this.номераToolStripMenuItem.Enabled = false;
                    this.управлениеПользователямиToolStripMenuItem.Enabled = false;
                    this.Text = $"Отель: Управление (Менеджер: {DataStore.CurrentUser.Login}) | {DateTime.Now:dd.MM.yyyy}";
                }
                else
                {
                    this.Text = $"Отель: Управление (Администратор: {DataStore.CurrentUser.Login}) | {DateTime.Now:dd.MM.yyyy}";
                }
            }
        }

        private void сменитьПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?",
                "Смена пользователя", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Logger.Log($"Выход из системы. Пользователь: {DataStore.CurrentUser?.Login}");
                DataStore.CurrentUser = null;
                Application.Restart();
            }
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Информационная система управления бронированием гостиничных номеров\n\n" +
                "Версия: 1.0\n" +
                "Модель: M/M/c (теория массового обслуживания)\n" +
                "Технологии: C# WinForms, PostgreSQL, OxyPlot, ClosedXML\n\n" +
                "Функции:\n" +
                "• Расчет показателей СМО\n" +
                "• Управление номерами и бронями\n" +
                "• Прогнозирование и рекомендации\n" +
                "• Экспорт в Excel\n\n" +
                "© 2026",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
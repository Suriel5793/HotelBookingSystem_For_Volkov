using System;
using System.Linq;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class ExternalFactorsForm : Form
    {
        private DatabaseService _db;
        private bool _isEditing = false;
        private int _currentEditId = -1;

        public ExternalFactorsForm()
        {
            InitializeComponent();
            _db = new DatabaseService();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var factors = _db.GetAllFactors();
                dgvFactors.DataSource = null;
                dgvFactors.DataSource = factors.Select(f => new
                {
                    f.FactorId,
                    Тип = f.Type,
                    Дата = f.Date.ToShortDateString(),
                    Значение = f.Value,
                    Коэффициент = f.ImpactCoefficient,
                    Описание = f.Description
                }).ToList();

                dgvFactors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                lblStatus.Text = $"Всего факторов: {dgvFactors.RowCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            _isEditing = false;
            _currentEditId = -1;
            EnableEditMode(true);
        }
    }
}
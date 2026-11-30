using System;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class ModelInputForm : Form
    {
        private readonly MmcCalculator _calculator;

        public ModelInputForm()
        {
            InitializeComponent();
            _calculator = new MmcCalculator();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtLambda.Text, out double lambda) || lambda <= 0) { MessageBox.Show("Введите корректное значение λ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!double.TryParse(txtMu.Text, out double mu) || mu <= 0) { MessageBox.Show("Введите корректное значение μ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtC.Text, out int c) || c <= 0) { MessageBox.Show("Введите корректное значение c", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                var inputModel = new QueueModel { Lambda = lambda, Mu = mu, C = c };
                var result = _calculator.Calculate(inputModel);

                DataStore.LastLambda = lambda;
                DataStore.LastMu = mu;
                DataStore.LastC = c;

                DisplayResults(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчёте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
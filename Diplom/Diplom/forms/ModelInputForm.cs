using System;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class ModelInputForm : Form
    {
        private readonly MmcCalculator _calculator;
        private ToolTip _toolTip;

        public ModelInputForm()
        {
            InitializeComponent();
            _calculator = new MmcCalculator();

            this.AcceptButton = btnCalculate;
            this.CancelButton = btnClose;
            this.FormClosing += new FormClosingEventHandler(this.ModelInputForm_FormClosing);

            _toolTip = new ToolTip();
            _toolTip.SetToolTip(txtLambda, "Интенсивность бронирований (сколько заявок поступает в день)");
            _toolTip.SetToolTip(txtMu, "Интенсивность обслуживания (сколько номеров освобождается в день)");
            _toolTip.SetToolTip(txtC, "Количество номеров в отеле (каналов обслуживания)");
            _toolTip.SetToolTip(btnCalculate, "Запустить расчёт показателей модели M/M/c");
            _toolTip.SetToolTip(btnClear, "Очистить все поля");
            _toolTip.SetToolTip(btnHelp, "Открыть окно со справкой по переменным");
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidationHelper.IsValidDouble(txtLambda.Text, out double lambda))
                {
                    MessageBox.Show("Введите корректное значение λ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!ValidationHelper.IsValidDouble(txtMu.Text, out double mu))
                {
                    MessageBox.Show("Введите корректное значение μ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtC.Text, out int c) || c <= 0)
                {
                    MessageBox.Show("Введите корректное значение c", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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

        private void DisplayResults(QueueModel result)
        {
            var invariant = System.Globalization.CultureInfo.InvariantCulture;
            lblRhoValue.Text = result.Rho.ToString("0.0000", invariant);

            if (!result.IsStable)
            {
                lblStabilityValue.Text = "⚠️ НЕСТАБИЛЬНА";
                lblStabilityValue.ForeColor = System.Drawing.Color.Red;
                lblRhoValue.ForeColor = System.Drawing.Color.Red;
                return;
            }

            lblStabilityValue.Text = "✅ СТАБИЛЬНА";
            lblStabilityValue.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);

            lblP0Value.Text = result.P0.ToString();
            lblLValue.Text = result.L.ToString("0.00", invariant);
            lblWValue.Text = $"{result.W.ToString("0.00", invariant)} дн. ({(result.W * 24).ToString("0.0", invariant)} ч.)";
            lblLqValue.Text = result.Lq.ToString("0.00", invariant);
            lblWqValue.Text = $"{result.Wq.ToString("0.00", invariant)} дн. ({(result.Wq * 24).ToString("0.0", invariant)} ч.)";
            lblPRejectValue.Text = (result.P_reject * 100).ToString("0.00", invariant) + "%";
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtLambda.Clear();
            txtMu.Clear();
            txtC.Clear();
            lblRhoValue.Text = "—";
            lblStabilityValue.Text = "—";
            lblP0Value.Text = "—";
            lblLValue.Text = "—";
            lblWValue.Text = "—";
            lblLqValue.Text = "—";
            lblWqValue.Text = "—";
            lblPRejectValue.Text = "—";
            txtLambda.Focus();
        }

        private void BtnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Справка по переменным модели M/M/c:\n\n" +
                "λ (лямбда) — интенсивность бронирований (сколько заявок поступает в день).\n" +
                "μ (мю) — интенсивность обслуживания (сколько номеров освобождается в день).\n" +
                "c — количество номеров в отеле (каналов обслуживания).\n\n" +
                "ρ (ро) = λ / (c * μ) — коэффициент загрузки.\n" +
                "Если ρ ≥ 1 — система нестабильна (очередь растёт бесконечно).",
                "Справка по модели",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ModelInputForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Вы уверены, что хотите закрыть окно?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) e.Cancel = true;
            }
        }
    }
}
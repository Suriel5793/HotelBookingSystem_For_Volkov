using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class ForecastForm : Form
    {
        private MmcCalculator _calculator;
        private RecommendationService _recommendationService;
        private DatabaseService _db;
        private double _realLambda;
        private double _realMu;
        private int _realC;
        private double _factorsImpact;
        private double _adjustedLambda;
        private double _cancelRate;
        private double _seasonalityImpact = 1.0;

        private readonly Dictionary<int, double> _seasonality = new Dictionary<int, double>
        {
            { 1, 0.8 }, { 2, 0.8 }, { 3, 0.9 }, { 4, 1.0 }, { 5, 1.1 }, { 6, 1.3 },
            { 7, 1.5 }, { 8, 1.5 }, { 9, 1.2 }, { 10, 1.0 }, { 11, 0.9 }, { 12, 1.1 }
        };

        public ForecastForm()
        {
            InitializeComponent();
            _calculator = new MmcCalculator();
            _recommendationService = new RecommendationService();
            _db = new DatabaseService();

            LoadRealData();
            LoadForecast();
        }

        private void LoadRealData()
        {
            _realLambda = _db.CalculateRealLambda();
            if (_realLambda <= 0) _realLambda = 5.87;

            _realMu = _db.CalculateRealMu();
            if (_realMu <= 0) _realMu = 0.5;

            _realC = _db.GetRealRoomCount();
            if (_realC <= 0) _realC = 10;

            _cancelRate = _db.CalculateCancellationRate();
            _realLambda = _realLambda * (1 - _cancelRate);

            int currentMonth = DateTime.Now.Month;
            _seasonalityImpact = _seasonality.ContainsKey(currentMonth) ? _seasonality[currentMonth] : 1.0;
            _realLambda = _realLambda * _seasonalityImpact;

            _factorsImpact = _db.GetFactorsImpact(DateTime.Now.AddDays(7));
            _adjustedLambda = _realLambda * _factorsImpact;
        }

        private void LoadForecast()
        {
            lblCurrentParams.Text = $"λ = {_adjustedLambda:F2} (факторы: {_factorsImpact:F2}×, " +
                                    $"отмены: {_cancelRate * 100:F1}%, " +
                                    $"сезон: {_seasonalityImpact:F2}×), " +
                                    $"μ = {_realMu:F2}, c = {_realC}";
            var input = new QueueModel { Lambda = _adjustedLambda, Mu = _realMu, C = _realC };
            var result = _calculator.Calculate(input);

            if (!result.IsStable)
            {
                lblForecast.Text = "СИСТЕМА НЕСТАБИЛЬНА!";
                lblForecast.ForeColor = System.Drawing.Color.FromArgb(220, 20, 60);
                var recommendations = _recommendationService.GenerateRecommendations(result, _adjustedLambda, _realMu, _realC);
                lblRecommendations.Text = string.Join("\n", recommendations);
                lblRevenue.Text = "—";
                return;
            }

            double occupancyRate = result.Rho * 100;
            lblForecast.Text = $"Прогноз загрузки (ρ): {occupancyRate:F1}% (с учётом факторов и отмен)";
            lblForecast.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);

            var rooms = _db.GetAllRooms();
            decimal avgPrice = rooms.Count > 0 ? rooms.Average(r => r.BasePricePerNight) : 4000m;
            decimal expectedRevenue = _recommendationService.ForecastRevenue(_adjustedLambda, result.P_reject, avgPrice);
            lblRevenue.Text = $"{expectedRevenue:C0}";

            var recommendationsList = _recommendationService.GenerateRecommendations(result, _adjustedLambda, _realMu, _realC);
            lblRecommendations.Text = string.Join("\n\n", recommendationsList);
        }

        private void BtnFindOptimalC_Click(object sender, EventArgs e)
        {
            var rooms = _db.GetAllRooms();
            decimal avgPrice = rooms.Count > 0 ? rooms.Average(r => r.BasePricePerNight) : 4000m;
            decimal avgCost = rooms.Count > 0 ? rooms.Average(r => r.MaintenanceCost) : 1500m;

            int optimalC = _recommendationService.FindOptimalCByProfit(_adjustedLambda, _realMu, avgPrice, avgCost);

            if (optimalC > 0)
            {
                string message = $"Оптимальное количество номеров при Pотк ≤ 5%: {optimalC}\n\n" +
                                 $"Текущее количество: {_realC}\nСредняя цена: {avgPrice:C0}\nСредние затраты: {avgCost:C0}\n\n";

                if (optimalC > _realC) message += $"Рекомендуется добавить {optimalC - _realC} номеров";
                else if (optimalC < _realC) message += $"Количество номеров можно уменьшить на {_realC - optimalC}";
                else message += $"Текущее количество оптимально";

                MessageBox.Show(message, "Рекомендация по количеству номеров", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Не удалось найти оптимальное количество номеров.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadRealData();
            LoadForecast();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                sfd.FileName = $"Прогноз_{DateTime.Now:yyyy-MM-dd}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var exportService = new ExcelExportService();
                        var input = new QueueModel { Lambda = _adjustedLambda, Mu = _realMu, C = _realC };
                        var result = _calculator.Calculate(input);

                        exportService.ExportForecast(sfd.FileName, _adjustedLambda, _realMu, _realC,
                            result.Rho, result.P_reject,
                            _recommendationService.ForecastRevenue(_adjustedLambda, result.P_reject, 4000m),
                            lblRecommendations.Text);

                        MessageBox.Show("Отчет успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
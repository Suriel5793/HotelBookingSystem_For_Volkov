using System;
using System.Linq;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using OxyPlot.Annotations;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class ChartsForm : Form
    {
        private MmcCalculator _calculator;
        private DatabaseService _db;
        private double _realLambda;
        private double _realMu;
        private int _realC;
        private decimal _avgPrice;
        private decimal _avgCost;

        public ChartsForm()
        {
            InitializeComponent();
            _calculator = new MmcCalculator();
            _db = new DatabaseService();

            LoadRealData();
            LoadCharts();
        }

        private void LoadRealData()
        {
            _realLambda = _db.CalculateRealLambda();
            if (_realLambda <= 0) _realLambda = 5.87;

            _realMu = _db.CalculateRealMu();
            if (_realMu <= 0) _realMu = 0.5;

            _realC = _db.GetRealRoomCount();
            if (_realC <= 0) _realC = 10;

            var rooms = _db.GetAllRooms();
            _avgPrice = rooms.Count > 0 ? rooms.Average(r => r.BasePricePerNight) : 4000m;
            _avgCost = rooms.Count > 0 ? rooms.Average(r => r.MaintenanceCost) : 1500m;

            this.Text = $"Аналитика — Графики (λ={_realLambda:F2}, μ={_realMu:F2}, c={_realC})";
        }

        private void LoadCharts()
        {
            PlotLvsC();
            PlotPRejectVsC();
            PlotWvsLambda();
            PlotProfitVsC();
        }

        private void PlotLvsC()
        {
            int minStableC = (int)Math.Ceiling(_realLambda / _realMu) + 1;
            int startC = Math.Max(1, minStableC - 10);
            int endC = minStableC + 50;

            var model = new PlotModel { Title = "Среднее число заявок (L) в зависимости от количества номеров", Background = OxyColor.FromRgb(253, 245, 230) };
            var series = new LineSeries { Title = "L(c)", MarkerType = MarkerType.Circle, MarkerSize = 4, MarkerFill = OxyColor.FromRgb(139, 69, 19), StrokeThickness = 3, Color = OxyColor.FromRgb(139, 69, 19), InterpolationAlgorithm = InterpolationAlgorithms.CanonicalSpline };

            for (int c = startC; c <= endC; c++)
            {
                double rho = _realLambda / (c * _realMu);
                if (rho >= 1) continue;
                var input = new QueueModel { Lambda = _realLambda, Mu = _realMu, C = c };
                var result = _calculator.Calculate(input);
                series.Points.Add(new DataPoint(c, result.L));
            }
            model.Series.Add(series);

            var currentLine = new LineAnnotation { Type = LineAnnotationType.Vertical, X = _realC, Color = OxyColors.IndianRed, LineStyle = LineStyle.Dash, StrokeThickness = 2, Text = $"Текущее c = {_realC}", TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right };
            model.Annotations.Add(currentLine);

            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Количество номеров (c)", Minimum = startC, Maximum = endC });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Среднее число заявок (L)", Minimum = 0 });
            plotLvsC.Model = model;
        }

        private void PlotPRejectVsC()
        {
            int minStableC = (int)Math.Ceiling(_realLambda / _realMu) + 1;
            int startC = Math.Max(1, minStableC - 10);
            int endC = minStableC + 50;

            var model = new PlotModel { Title = "Вероятность отказа (Pотк) в зависимости от количества номеров", Background = OxyColor.FromRgb(253, 245, 230) };
            var series = new LineSeries { Title = "Pотк(c), %", MarkerType = MarkerType.Circle, MarkerSize = 4, MarkerFill = OxyColor.FromRgb(178, 34, 34), StrokeThickness = 3, Color = OxyColor.FromRgb(178, 34, 34), InterpolationAlgorithm = InterpolationAlgorithms.CanonicalSpline };

            for (int c = startC; c <= endC; c++)
            {
                double rho = _realLambda / (c * _realMu);
                if (rho >= 1) continue;
                var input = new QueueModel { Lambda = _realLambda, Mu = _realMu, C = c };
                var result = _calculator.Calculate(input);
                series.Points.Add(new DataPoint(c, result.P_reject * 100));
            }
            model.Series.Add(series);

            model.Annotations.Add(new LineAnnotation { Type = LineAnnotationType.Horizontal, Y = 5, Color = OxyColors.DarkRed, LineStyle = LineStyle.Dot, StrokeThickness = 2, Text = "Допустимый предел 5%", TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right, TextVerticalAlignment = OxyPlot.VerticalAlignment.Top });
            model.Annotations.Add(new LineAnnotation { Type = LineAnnotationType.Vertical, X = _realC, Color = OxyColors.IndianRed, LineStyle = LineStyle.Dash, StrokeThickness = 2, Text = $"Текущее c = {_realC}", TextHorizontalAlignment = OxyPlot.HorizontalAlignment.Right });

            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Количество номеров (c)", Minimum = startC, Maximum = endC });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Вероятность отказа (%)", Minimum = 0, Maximum = 100 });
            plotPRejectVsC.Model = model;
        }
    }
}
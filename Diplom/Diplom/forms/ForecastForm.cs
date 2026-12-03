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
    }
}
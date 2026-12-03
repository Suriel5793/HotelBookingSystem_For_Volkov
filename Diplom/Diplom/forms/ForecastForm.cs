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
    }
}
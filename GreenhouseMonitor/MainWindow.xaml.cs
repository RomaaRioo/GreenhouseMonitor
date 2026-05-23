using GreenhouseMonitor.Models;
using GreenhouseMonitor.Services;
using GreenhouseMonitor.Views;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace GreenhouseMonitor
{
    public partial class MainWindow : Window
    {
        private readonly SensorSimulator _simulator = new();
        private readonly DatabaseService _db = new();
        private readonly SettingsService _settSvc = new();
        private AppSettings _settings;
        private System.Timers.Timer _timer = null!;

        private readonly LineSeries _tempSeries = new() { Title = "Температура (°C)", Color = OxyColors.OrangeRed };
        private readonly LineSeries _humSeries = new() { Title = "Вологість (%)", Color = OxyColors.SteelBlue };
        private readonly PlotModel _plotModel = new() { Title = "Показники в реальному часі" };

        public MainWindow()
        {
            InitializeComponent();
            _settings = _settSvc.Load();

            SetupChart();
            StartTimer();
        }

        private void SetupChart()
        {
            _plotModel.Axes.Add(new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "HH:mm:ss",
                Title = "Час",
                IntervalType = DateTimeIntervalType.Seconds,
                MajorGridlineStyle = LineStyle.Dot
            });

            _plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Значення",
                Minimum = 0,
                Maximum = 100,
                MajorGridlineStyle = LineStyle.Dot
            });

            _plotModel.Series.Add(_tempSeries);
            _plotModel.Series.Add(_humSeries);

            Chart.Model = _plotModel;
        }

        private void StartTimer()
        {
            _timer = new System.Timers.Timer(_settings.IntervalSeconds * 1000);
            _timer.Elapsed += OnTick;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private void OnTick(object? sender, System.Timers.ElapsedEventArgs e)
        {
            var reading = _simulator.GetNext();
            _db.Save(reading);
            Dispatcher.Invoke(() => UpdateUI(reading));
        }

        private void UpdateUI(SensorReading r)
        {
            LblTemp.Text = $"{r.Temperature} °C";
            LblHum.Text = $"{r.Humidity} %";
            LblCO2.Text = $"{r.CO2} ppm";
            LblLight.Text = $"{r.Light} lux";

            SetCard(CardTemp, LblTempStatus, r.Temperature, _settings.TempMin, _settings.TempMax);
            SetCard(CardHum, LblHumStatus, r.Humidity, _settings.HumMin, _settings.HumMax);
            SetCard(CardCO2, LblCO2Status, r.CO2, _settings.CO2Min, _settings.CO2Max);
            SetCard(CardLight, LblLightStatus, r.Light, _settings.LightMin, _settings.LightMax);

            var x = DateTimeAxis.ToDouble(r.Timestamp);
            _tempSeries.Points.Add(new DataPoint(x, r.Temperature));
            _humSeries.Points.Add(new DataPoint(x, r.Humidity));

            if (_tempSeries.Points.Count > 40)
            {
                _tempSeries.Points.RemoveAt(0);
                _humSeries.Points.RemoveAt(0);
            }

            _plotModel.InvalidatePlot(true);
            LblStatus.Text = $"Останнє оновлення: {r.Timestamp:HH:mm:ss}";
        }

        private static void SetCard(System.Windows.Controls.Border card,
                                    System.Windows.Controls.TextBlock lbl,
                                    double val, double min, double max)
        {
            bool ok = val >= min && val <= max;
            card.Background = new SolidColorBrush(ok
                ? Color.FromRgb(200, 230, 201)
                : Color.FromRgb(255, 205, 210));
            lbl.Text = ok ? "✔ норма" : "⚠ відхилення";
            lbl.Foreground = new SolidColorBrush(ok ? Colors.DarkGreen : Colors.DarkRed);
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            var win = new SettingsWindow(_settings);
            if (win.ShowDialog() == true)
            {
                _settings = win.Result;
                _settSvc.Save(_settings);
                _timer.Interval = _settings.IntervalSeconds * 1000;
            }
            _timer.Start();
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
            => new HistoryWindow(_db).ShowDialog();

        protected override void OnClosed(EventArgs e)
        {
            _timer.Stop();
            base.OnClosed(e);
        }
    }
}
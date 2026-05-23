using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using GreenhouseMonitor.Models;
using GreenhouseMonitor.Services;
using Microsoft.Win32;

namespace GreenhouseMonitor.Views
{
    public partial class HistoryWindow : Window
    {
        private readonly DatabaseService _db;
        private List<SensorReading> _current = new();

        public HistoryWindow(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
            LoadAll();
        }

        private void LoadAll()
        {
            _current = _db.GetLast(500);
            Grid.ItemsSource = _current;
        }

        private void DpFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DpFilter.SelectedDate is DateTime date)
            {
                _current = _db.GetByDate(date);
                Grid.ItemsSource = _current;
            }
        }

        private void BtnAll_Click(object sender, RoutedEventArgs e)
        {
            DpFilter.SelectedDate = null;
            LoadAll();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (_current.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту.");
                return;
            }

            var dlg = new SaveFileDialog
            {
                Filter = "CSV файл|*.csv",
                FileName = $"greenhouse_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("Час,Температура (°C),Вологість (%),CO2 (ppm),Освітленість (lux)");

            foreach (var r in _current)
                sb.AppendLine($"{r.Timestamp:dd.MM.yyyy HH:mm:ss},{r.Temperature},{r.Humidity},{r.CO2},{r.Light}");

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Файл збережено успішно!", "Експорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
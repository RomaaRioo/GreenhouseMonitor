using System.Windows;
using System.Windows.Controls;
using GreenhouseMonitor.Models;

namespace GreenhouseMonitor.Views
{
    public partial class SettingsWindow : Window
    {
        public AppSettings Result { get; private set; }

        public SettingsWindow(AppSettings current)
        {
            InitializeComponent();
            Result = current;

            // Заповнення полів поточними значеннями
            TbTempMin.Text = current.TempMin.ToString();
            TbTempMax.Text = current.TempMax.ToString();
            TbHumMin.Text = current.HumMin.ToString();
            TbHumMax.Text = current.HumMax.ToString();
            TbCO2Min.Text = current.CO2Min.ToString();
            TbCO2Max.Text = current.CO2Max.ToString();
            TbLightMin.Text = current.LightMin.ToString();
            TbLightMax.Text = current.LightMax.ToString();

            // Вибір інтервалу у ComboBox
            foreach (ComboBoxItem item in CbInterval.Items)
                if (item.Content.ToString() == current.IntervalSeconds.ToString())
                    CbInterval.SelectedItem = item;

            if (CbInterval.SelectedItem == null)
                CbInterval.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!TryParse(out var s)) return;
            Result = s;
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
            => DialogResult = false;

        private bool TryParse(out AppSettings s)
        {
            s = new AppSettings();
            try
            {
                s.TempMin = double.Parse(TbTempMin.Text);
                s.TempMax = double.Parse(TbTempMax.Text);
                s.HumMin = double.Parse(TbHumMin.Text);
                s.HumMax = double.Parse(TbHumMax.Text);
                s.CO2Min = int.Parse(TbCO2Min.Text);
                s.CO2Max = int.Parse(TbCO2Max.Text);
                s.LightMin = int.Parse(TbLightMin.Text);
                s.LightMax = int.Parse(TbLightMax.Text);
                s.IntervalSeconds = int.Parse(((ComboBoxItem)CbInterval.SelectedItem).Content.ToString()!);
                return true;
            }
            catch
            {
                MessageBox.Show("Перевірте правильність введених значень.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
    }
}
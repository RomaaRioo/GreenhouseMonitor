using System;
using System.Collections.Generic;
using System.Text;

namespace GreenhouseMonitor.Models
{
    public class AppSettings
    {
        public double TempMin { get; set; } = 18.0;
        public double TempMax { get; set; } = 26.0;

        public double HumMin { get; set; } = 60.0;
        public double HumMax { get; set; } = 80.0;

        public int CO2Min { get; set; } = 800;
        public int CO2Max { get; set; } = 1200;

        public int LightMin { get; set; } = 10000;
        public int LightMax { get; set; } = 30000;

        public int IntervalSeconds { get; set; } = 5;
    }
}

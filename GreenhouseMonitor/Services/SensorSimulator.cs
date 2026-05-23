using GreenhouseMonitor.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GreenhouseMonitor.Services
{

    public class SensorSimulator
    {
        private readonly Random _rnd = new();

        private double _temp = 22.0;
        private double _hum = 68.0;
        private double _co2 = 950.0;
        private double _light = 16000.0;

        public SensorReading GetNext()
        {
            _temp = Clamp(_temp + _rnd.NextDouble() * 0.6 - 0.3, 10, 40);
            _hum = Clamp(_hum + _rnd.NextDouble() * 1.0 - 0.5, 20, 100);
            _co2 = Clamp(_co2 + _rnd.NextDouble() * 20 - 10, 400, 2000);
            _light = Clamp(_light + _rnd.NextDouble() * 400 - 200, 0, 50000);

            return new SensorReading
            {
                Temperature = Math.Round(_temp, 1),
                Humidity = Math.Round(_hum, 1),
                CO2 = (int)Math.Round(_co2),
                Light = (int)Math.Round(_light),
                Timestamp = DateTime.Now
            };
        }

        private static double Clamp(double val, double min, double max)
            => Math.Max(min, Math.Min(max, val));
    }
}

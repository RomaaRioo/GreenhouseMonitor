using GreenhouseMonitor.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GreenhouseMonitor.Services
{
    public class DatabaseService
    {
        public DatabaseService()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
        }

        public void Save(SensorReading reading)
        {
            using var db = new AppDbContext();
            db.Readings.Add(reading);
            db.SaveChanges();
        }

        /// <summary>Повертає останні N записів, відсортовані від найстарішого.</summary>
        public List<SensorReading> GetLast(int count = 60)
        {
            using var db = new AppDbContext();
            return db.Readings
                     .OrderByDescending(r => r.Timestamp)
                     .Take(count)
                     .OrderBy(r => r.Timestamp)
                     .ToList();
        }

        /// <summary>Повертає записи за вказану дату.</summary>
        public List<SensorReading> GetByDate(DateTime date)
        {
            using var db = new AppDbContext();
            return db.Readings
                     .Where(r => r.Timestamp.Date == date.Date)
                     .OrderBy(r => r.Timestamp)
                     .ToList();
        }
    }
}

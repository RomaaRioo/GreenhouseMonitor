using GreenhouseMonitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GreenhouseMonitor.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<SensorReading> Readings { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder opts)
            => opts.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=GreenhouseDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}

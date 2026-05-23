using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GreenhouseMonitor.Models
{
    [Table("SensorReadings")]
    public class SensorReading
    {
        [Key]
        public int Id { get; set; }

        public double Temperature { get; set; }  
        public double Humidity { get; set; }   
        public int CO2 { get; set; }   
        public int Light { get; set; }   

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}

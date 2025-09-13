using System;

namespace AirMonitors
{
    public class Reading
    {
        public DateTime Date { get; }
        public double ParticulateValue { get; }
        public double Temperature { get; }
        public double Humidity { get; }

        public Reading(DateTime date, double particulateValue, double temperature, double humidity)
        {
            this.Date = date;
            this.ParticulateValue = particulateValue;
            this.Temperature = temperature;
            this.Humidity = humidity;
        }

        public override String ToString()
        {
            return string.Format("{0}: {1} μg/m3, Temp: {2}°C, Humidity: {3}%", this.Date.ToString("dd/MM/yyyy"), this.ParticulateValue, this.Temperature, this.Humidity);
        }
    }
}

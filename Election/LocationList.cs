using System;
using System.Collections.Generic;
using System.Linq;

namespace AirMonitors
{
    public class LocationList
    {
        public List<Location> Locations { get; }

        public LocationList()
        {
            this.Locations = new List<Location>();
        }

        // Method to calculate total particulates for each location
        public List<string> CalculateTotalParticulatesByLocation()
        {
            return Locations.Select(location => new
            {
                LocationName = location.Name,
                TotalParticulates = location.Readings.Sum(reading => reading.ParticulateValue)
            })
            .OrderBy(location => location.LocationName) // Optional: sort alphabetically by location name
            .Select(location => $"{location.LocationName}: {location.TotalParticulates} μg/m3")
            .ToList();
        }

        // Method to calculate total particulates across all locations for each date
        public List<string> CalculateTotalParticulatesByDate()
        {
            return Locations.SelectMany(location => location.Readings)
                .GroupBy(reading => reading.Date)
                .Select(group => new
                {
                    Date = group.Key,
                    TotalParticulates = group.Sum(reading => reading.ParticulateValue)
                })
                .OrderBy(group => group.Date)
                .Select(group => $"{group.Date.ToString("dd/MM/yyyy")}: {group.TotalParticulates} μg/m3")
                .ToList();
        }

        // Method to find the location with the largest individual particulate reading
        public string FindLocationWithHighestReading()
        {
            var highestReading = Locations
                .SelectMany(location => location.Readings)
                .OrderByDescending(reading => reading.ParticulateValue)
                .FirstOrDefault();

            return highestReading != null ?
                $"Highest Reading: {highestReading.ParticulateValue} μg/m3 at {Locations.First(loc => loc.Readings.Contains(highestReading)).Name} on {highestReading.Date.ToString("dd/MM/yyyy")}" :
                "No readings available.";
        }
    }
}

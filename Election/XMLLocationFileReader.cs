using System;
using System.IO;
using System.Xml.Linq;
using System.Linq;

namespace AirMonitors
{
    public class XMLLocationFileReader : ILocationFileReader // Rename the interface accordingly
    {
        public Location ReadLocationDataFromFile(ConfigRecord configRecord)
        {
            // Ensure the file exists
            if (!File.Exists(configRecord.Filename))
            {
                Console.WriteLine("File not found: " + configRecord.Filename);
                return null; // File does not exist
            }

            try
            {
                XDocument xmlDoc = XDocument.Load(configRecord.Filename);
                var locElement = xmlDoc.Element("Particulates").Element("Location");
                var location = new Location(locElement.Attribute("name").Value);

                foreach (var readingElement in locElement.Elements("Reading"))
                {
                    var date = DateTime.Parse(readingElement.Attribute("date").Value);
                    var value = double.Parse(readingElement.Element("value").Value);
                    var temperature = double.Parse(readingElement.Element("temperature").Value);
                    var humidity = double.Parse(readingElement.Element("humidity").Value);

                    var reading = new Reading(date, value, temperature, humidity);
                    location.Readings.Add(reading);
                }

                return location;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading XML file: " + ex.Message);
                return null; // Return null if any error occurs
            }
        }
    }
}

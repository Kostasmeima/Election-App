using System;
using System.Linq;
using System.Windows.Forms;

namespace AirMonitors
{
    public partial class FormsBasedUI : Form, ILocationUI
    {
        private ILocationFileReader fileReader;
        private ConfigData configData;
        private LocationList locationList;
        private PCQueue pcQueue;

        public FormsBasedUI(ILocationFileReader fileReader)
        {
            InitializeComponent();
            this.fileReader = fileReader;
            this.locationList = new LocationList();
            this.configData = new ConfigData();
            SetupConfigData();
        }

        private void configBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear existing data
                locationList.Locations.Clear();

                // Setup or reload configuration data
                SetupConfigData();

                // Check if any files were loaded successfully
                if (configData.configRecords.Any())
                {
                    MessageBox.Show("Configuration has been loaded!", "Config Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RunProducerConsumerBtn.Enabled = true;  // Enable the button to allow further processing
                }
                else
                {
                    MessageBox.Show("No configuration data loaded. Check file paths and accessibility.", "Config Load Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load configuration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public void SetupConfigData()
        {
            configData.configRecords.Add(new ConfigRecord("Location1.xml"));
            configData.configRecords.Add(new ConfigRecord("Location2.xml"));
            configData.configRecords.Add(new ConfigRecord("Location3.xml"));
            configData.configRecords.Add(new ConfigRecord("Location4.xml"));
            configData.configRecords.Add(new ConfigRecord("Location5.xml"));

        }

        private void RunProducerConsumerBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Assuming RunProducerConsumer also checks for data integrity or successful completion
                RunProducerConsumer();

                // Check if the data is actually loaded and valid, then enable the display button
                if (locationList.Locations.Any())  // Assuming locationList holds the loaded data
                {
                    locationBtn.Enabled = true;  // Enable the button to display locations
                    MessageBox.Show("Data loaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No data loaded. Please check the configurations or data sources.", "Loading Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to process data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RunProducerConsumer()
        {
            this.pcQueue = new PCQueue(4);
            Producer producer1 = new Producer("P1", pcQueue, configData, fileReader);
            Producer producer2 = new Producer("P2", pcQueue, configData, fileReader);
            Consumer consumer1 = new Consumer("C1", pcQueue, locationList);
            Consumer consumer2 = new Consumer("C2", pcQueue, locationList);

            // Assuming proper thread handling in Producer and Consumer
        }

        private void locationBtn_Click(object sender, EventArgs e)
        {
            // Call the method to display locations
            DisplayLocations();
        }
        public void DisplayLocations()
        {
            locationsListBox.Items.Clear();
            foreach (var location in locationList.Locations.OrderBy(loc => loc.Name))
            {
                locationsListBox.Items.Add(location);
            }
            locationBtn.Enabled = false;    
        }

        public void DisplaySelectedLocationDetails(Location location)
        {
            detailsListBox.Items.Clear();
            foreach (var reading in location.Readings)
            {
                detailsListBox.Items.Add($"Date: {reading.Date.ToShortDateString()}, Value: {reading.ParticulateValue} μg/m3, Temp: {reading.Temperature}°C, Humidity: {reading.Humidity}%");
            }
        }

        private void locationsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear existing items in the details box
            detailsListBox.Items.Clear();

            // Get the currently selected item in the locationsListBox
            if (locationsListBox.SelectedItem is Location selectedLocation)
            {
                // Display details about the selected location. Assuming the Location class has a method to get details.
                foreach (var reading in selectedLocation.Readings)
                {
                    string details = $"Date: {reading.Date}, Value: {reading.ParticulateValue}μg/m3, Temp: {reading.Temperature}°C, Humidity: {reading.Humidity}%";
                    detailsListBox.Items.Add(details);
                }
            }
        }

        private void readingsBtn_Click(object sender, EventArgs e)
        {
            DisplayTotalParticulatesByLocation();
            DisplayTotalParticulatesByDate();
            DisplayHighestParticulateLocation();
        }

        public void DisplayTotalParticulatesByLocation()
        {
            totalParticulatesByLocationListBox.Items.Clear();
            foreach (var location in locationList.Locations)
            {
                double total = location.Readings.Sum(r => r.ParticulateValue);
                totalParticulatesByLocationListBox.Items.Add($"{location.Name}: {total} μg/m3");
            }
        }

        public void DisplayTotalParticulatesByDate()
        {
            totalParticulatesByDateListBox.Items.Clear();
            var totalsByDate = locationList.Locations
                .SelectMany(loc => loc.Readings)
                .GroupBy(r => r.Date)
                .Select(grp => $"{grp.Key.ToShortDateString()}: {grp.Sum(r => r.ParticulateValue)} μg/m3")
                .OrderBy(t => t);
            foreach (var total in totalsByDate)
            {
                totalParticulatesByDateListBox.Items.Add(total);
            }
        }

        public void DisplayHighestParticulateLocation()
        {
            if (locationList == null || locationList.Locations == null || !locationList.Locations.Any())
            {
                highestParticulateLabel.Text = "No data available";
                return;
            }

            // Find the highest particulate reading across all locations
            var highestReading = locationList.Locations
                .SelectMany(loc => loc.Readings)
                .OrderByDescending(r => r.ParticulateValue)
                .FirstOrDefault();

            if (highestReading == null)
            {
                highestParticulateLabel.Text = "No readings available";
            }
            else
            {
                var locationName = locationList.Locations
                    .FirstOrDefault(loc => loc.Readings.Contains(highestReading))?.Name;

                // Update the label with the highest particulate value, location, and date
                highestParticulateLabel.Text = $"Highest Recorded: {highestReading.ParticulateValue} μg/m3 at {locationName} on {highestReading.Date.ToShortDateString()}";
            }
        }



    }
}

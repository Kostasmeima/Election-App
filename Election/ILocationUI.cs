namespace AirMonitors
{
    public interface ILocationUI
    {
        // Setup initial data for the application, such as loading configuration files
        void SetupConfigData();

        // Run the producer/consumer pattern to process XML data files
        void RunProducerConsumer();

        // Display details of all locations, including readings for particulates, temperature, and humidity
        void DisplayLocations();

        // Display total particulates for each location
        void DisplayTotalParticulatesByLocation();

        // Display total particulates across all locations for each date
        void DisplayTotalParticulatesByDate();

        // Display the location with the largest individual particulate reading
        void DisplayHighestParticulateLocation();
    }
}

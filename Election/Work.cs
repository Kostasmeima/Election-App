namespace AirMonitors
{
    public class Work
    {
        public ConfigRecord configRecord { get; }
        private ILocationFileReader fileReader;

        public Work(ConfigRecord configRecord, ILocationFileReader fileReader)
        {
            this.configRecord = configRecord;
            this.fileReader = fileReader;
        }

        public Location ReadData()
        {
            // Reads the specified file and extracts the location data from it
            return fileReader.ReadLocationDataFromFile(configRecord);
        }
    }
}

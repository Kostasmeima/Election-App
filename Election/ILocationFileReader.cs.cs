namespace AirMonitors
{
    public interface ILocationFileReader
    {
        Location ReadLocationDataFromFile(ConfigRecord configRecord);
    }
}

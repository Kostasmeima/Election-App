using System;

namespace AirMonitors
{
    public class ConfigRecord
    {
        public String Filename { get; }

        public ConfigRecord(String Filename)
        {
            this.Filename = Filename;
        }

        public override String ToString()
        {
            return String.Format("{0}", Filename);
        }
    }
}

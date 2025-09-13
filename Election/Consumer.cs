using System;
using System.Threading;

namespace AirMonitors
{
    public class Consumer
    {
        private static int runningThreads = 0;
        private static object locker = new object();

        public Thread T { get; }
        private bool finished;
        private PCQueue pcQueue;
        private LocationList locationList;  

        public static int RunningThreads
        {
            get
            {
                lock (locker)
                {
                    return runningThreads;
                }
            }
            private set
            {
                lock (locker)
                {
                    runningThreads = value;
                }
            }
        }

        public bool Finished
        {
            get
            {
                lock (locker)
                {
                    return finished;
                }
            }
            set
            {
                lock (locker)
                {
                    finished = value;
                }
            }
        }

        public Consumer(string id, PCQueue pcQueue, LocationList locationList)
        {
            this.pcQueue = pcQueue;
            this.locationList = locationList;
            T = new Thread(Run);
            T.Start();
            RunningThreads++;
        }

        private void Run()
        {
            while (!Finished)
            {
                var workItem = pcQueue.DequeueItem();
                if (workItem != null)
                {
                    var location = workItem.ReadData();
                    if (location != null)
                    {
                        lock (locationList)
                        {
                            locationList.Locations.Add(location);
                        }
                    }
                }
                Thread.Sleep(10); // Simulate processing time
            }
            RunningThreads--;
        }
    }
}
